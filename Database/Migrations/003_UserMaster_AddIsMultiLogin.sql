-- Adds UserMaster.IsMultiLogin (1 = user may be logged in on several devices at once, 0 = single session).
-- Re-runnable. Existing users get 0.
IF COL_LENGTH('dbo.UserMaster', 'IsMultiLogin') IS NULL
BEGIN
    ALTER TABLE dbo.UserMaster
        ADD IsMultiLogin BIT NOT NULL
            CONSTRAINT DF_UserMaster_IsMultiLogin DEFAULT (0);
END
