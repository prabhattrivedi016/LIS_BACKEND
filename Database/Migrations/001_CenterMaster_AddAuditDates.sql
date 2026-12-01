-- Adds createdOn / updatedOn to dbo.CenterMaster for date-range search.
-- Safe to run more than once.

IF COL_LENGTH('dbo.CenterMaster', 'createdOn') IS NULL
BEGIN
    ALTER TABLE dbo.CenterMaster
        ADD createdOn DATETIME2(0) NOT NULL
            CONSTRAINT DF_CenterMaster_createdOn DEFAULT SYSDATETIME();
    -- Existing rows receive the current date/time as createdOn.
END
GO

IF COL_LENGTH('dbo.CenterMaster', 'updatedOn') IS NULL
BEGIN
    ALTER TABLE dbo.CenterMaster
        ADD updatedOn DATETIME2(0) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_CenterMaster_createdOn' AND object_id = OBJECT_ID('dbo.CenterMaster'))
BEGIN
    CREATE INDEX IX_CenterMaster_createdOn ON dbo.CenterMaster (createdOn);
END
GO
