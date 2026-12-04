-- Audit columns on EVERY table: createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId,
-- ipAddress, plus a trigger that writes the caller's IP (and user) on every insert / update.
--
-- Columns (only the missing ones are added):
--   createdBy VARCHAR(50) NULL, createdOn DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
--   uniqueId UNIQUEIDENTIFIER DEFAULT NEWID() (unique), ipAddress VARCHAR(45) NULL.
--   lastModifiedBy / lastModifiedOn: when a table already keeps the same value in
--   modifiedBy / modifiedOn (or updatedOn), the new column is a computed copy of it, so the stored
--   procedures and the API keep working unchanged; otherwise a plain NULL column.
--
-- Trigger TR_<table>_Audit (AFTER INSERT, UPDATE): the API puts the caller's IP and userName in
-- SESSION_CONTEXT ('ipAddress', 'userName') on every connection it opens (Data/SqlConnectionFactory),
-- and the trigger stamps every written row with them:
--   ipAddress = the caller's IP (insert and update),
--   createdBy = the user when the procedure left it empty (insert),
--   lastModifiedBy / lastModifiedOn = the user / now (update, real columns only).
--   Writes outside the API (scripts, migrations) have no session values and are left as they are.
-- Named 999 so it runs after every other migration: each deploy gives new tables their columns and trigger.
-- Safe to run more than once.

SET NOCOUNT ON;

DECLARE @table SYSNAME, @sql NVARCHAR(MAX), @full NVARCHAR(300);

DECLARE tables CURSOR LOCAL FAST_FORWARD FOR
    SELECT name FROM sys.tables WHERE is_ms_shipped = 0 AND SCHEMA_NAME(schema_id) = 'dbo' ORDER BY name;
OPEN tables;
FETCH NEXT FROM tables INTO @table;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @full = N'dbo.' + QUOTENAME(@table);

    IF COL_LENGTH(@full, 'createdBy') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE ' + @full + N' ADD createdBy VARCHAR(50) NULL;';
        EXEC (@sql);
    END

    IF COL_LENGTH(@full, 'createdOn') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE ' + @full + N' ADD createdOn DATETIME2(0) NOT NULL CONSTRAINT '
          + QUOTENAME(N'DF_' + @table + N'_createdOn') + N' DEFAULT (SYSDATETIME());';
        EXEC (@sql);
    END

    IF COL_LENGTH(@full, 'lastModifiedBy') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE ' + @full + N' ADD lastModifiedBy '
          + CASE WHEN COL_LENGTH(@full, 'modifiedBy') IS NOT NULL THEN N'AS (modifiedBy);'
                 ELSE N'VARCHAR(50) NULL;' END;
        EXEC (@sql);
    END

    IF COL_LENGTH(@full, 'lastModifiedOn') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE ' + @full + N' ADD lastModifiedOn '
          + CASE WHEN COL_LENGTH(@full, 'modifiedOn') IS NOT NULL THEN N'AS (modifiedOn);'
                 WHEN COL_LENGTH(@full, 'updatedOn') IS NOT NULL THEN N'AS (updatedOn);'
                 ELSE N'DATETIME2(0) NULL;' END;
        EXEC (@sql);
    END

    IF COL_LENGTH(@full, 'uniqueId') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE ' + @full + N' ADD uniqueId UNIQUEIDENTIFIER NOT NULL CONSTRAINT '
          + QUOTENAME(N'DF_' + @table + N'_uniqueId') + N' DEFAULT (NEWID()) CONSTRAINT '
          + QUOTENAME(N'UQ_' + @table + N'_uniqueId') + N' UNIQUE;';
        EXEC (@sql);
    END

    IF COL_LENGTH(@full, 'ipAddress') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE ' + @full + N' ADD ipAddress VARCHAR(45) NULL;';
        EXEC (@sql);
    END

    FETCH NEXT FROM tables INTO @table;
END
CLOSE tables;
DEALLOCATE tables;

-- the audit trigger of each table (joined to inserted on the primary key)
DECLARE @join NVARCHAR(MAX), @set NVARCHAR(MAX), @isComputed BIT, @col SYSNAME;

DECLARE tables2 CURSOR LOCAL FAST_FORWARD FOR
    SELECT t.name FROM sys.tables t
    WHERE t.is_ms_shipped = 0 AND SCHEMA_NAME(t.schema_id) = 'dbo'
      AND EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = t.object_id AND i.is_primary_key = 1)
    ORDER BY t.name;
OPEN tables2;
FETCH NEXT FROM tables2 INTO @table;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @full = N'dbo.' + QUOTENAME(@table);

    SELECT @join = STRING_AGG(N't.' + QUOTENAME(c.name) + N' = i.' + QUOTENAME(c.name), N' AND ')
    FROM sys.indexes ix
    JOIN sys.index_columns ic ON ic.object_id = ix.object_id AND ic.index_id = ix.index_id
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE ix.object_id = OBJECT_ID(@full) AND ix.is_primary_key = 1;

    SET @set = N't.ipAddress = COALESCE(@ip, t.ipAddress)';
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(@full) AND name = 'createdBy' AND is_computed = 0)
        SET @set += N', t.createdBy = CASE WHEN @isUpdate = 0 THEN COALESCE(t.createdBy, @user) ELSE t.createdBy END';
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(@full) AND name = 'lastModifiedBy' AND is_computed = 0)
        SET @set += N', t.lastModifiedBy = CASE WHEN @isUpdate = 1 THEN COALESCE(@user, t.lastModifiedBy) ELSE t.lastModifiedBy END';
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(@full) AND name = 'lastModifiedOn' AND is_computed = 0)
        SET @set += N', t.lastModifiedOn = CASE WHEN @isUpdate = 1 THEN SYSDATETIME() ELSE t.lastModifiedOn END';

    SET @sql = N'CREATE OR ALTER TRIGGER dbo.' + QUOTENAME(N'TR_' + @table + N'_Audit') + N' ON ' + @full + N'
AFTER INSERT, UPDATE
AS
BEGIN
    -- stamps the rows written through the API with the caller''s IP / user (see migration 999)
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;
    DECLARE @ip VARCHAR(45) = CAST(SESSION_CONTEXT(N''ipAddress'') AS VARCHAR(45)),
            @user VARCHAR(50) = CAST(SESSION_CONTEXT(N''userName'') AS VARCHAR(50));
    IF @ip IS NULL AND @user IS NULL RETURN;   -- not written through the API
    DECLARE @isUpdate BIT = CASE WHEN EXISTS (SELECT 1 FROM deleted) THEN 1 ELSE 0 END;
    UPDATE t SET ' + @set + N'
    FROM ' + @full + N' t
    JOIN inserted i ON ' + @join + N';
END';
    EXEC (@sql);

    FETCH NEXT FROM tables2 INTO @table;
END
CLOSE tables2;
DEALLOCATE tables2;
GO
