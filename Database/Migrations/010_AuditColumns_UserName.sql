-- createdBy / lastModifiedBy (RateListMaster: modifiedBy) now hold the logged-in user's
-- userName (the "userName" claim of the access token), not the UserId.
-- INT -> VARCHAR(50) (same size as UserMaster.UserName). A value that is still a UserId
-- is turned into that user's UserName. Safe to run more than once.

-- dbo.CenterMaster
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'CenterMaster' AND COLUMN_NAME = 'createdBy' AND DATA_TYPE = 'int')
    ALTER TABLE dbo.CenterMaster ALTER COLUMN createdBy VARCHAR(50) NULL;
GO
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'CenterMaster' AND COLUMN_NAME = 'lastModifiedBy' AND DATA_TYPE = 'int')
    ALTER TABLE dbo.CenterMaster ALTER COLUMN lastModifiedBy VARCHAR(50) NULL;
GO

-- dbo.UserMaster
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'UserMaster' AND COLUMN_NAME = 'CreatedBy' AND DATA_TYPE = 'int')
    ALTER TABLE dbo.UserMaster ALTER COLUMN CreatedBy VARCHAR(50) NULL;
GO
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'UserMaster' AND COLUMN_NAME = 'LastModifiedBy' AND DATA_TYPE = 'int')
    ALTER TABLE dbo.UserMaster ALTER COLUMN LastModifiedBy VARCHAR(50) NULL;
GO

-- dbo.RateListMaster
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'RateListMaster' AND COLUMN_NAME = 'createdBy' AND DATA_TYPE = 'int')
    ALTER TABLE dbo.RateListMaster ALTER COLUMN createdBy VARCHAR(50) NULL;
GO
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'RateListMaster' AND COLUMN_NAME = 'modifiedBy' AND DATA_TYPE = 'int')
    ALTER TABLE dbo.RateListMaster ALTER COLUMN modifiedBy VARCHAR(50) NULL;
GO

-- old values that were UserIds -> UserName
UPDATE t SET createdBy = u.UserName
FROM dbo.CenterMaster t JOIN dbo.UserMaster u ON t.createdBy = CAST(u.UserId AS VARCHAR(50));
UPDATE t SET lastModifiedBy = u.UserName
FROM dbo.CenterMaster t JOIN dbo.UserMaster u ON t.lastModifiedBy = CAST(u.UserId AS VARCHAR(50));
UPDATE t SET CreatedBy = u.UserName
FROM dbo.UserMaster t JOIN dbo.UserMaster u ON t.CreatedBy = CAST(u.UserId AS VARCHAR(50));
UPDATE t SET LastModifiedBy = u.UserName
FROM dbo.UserMaster t JOIN dbo.UserMaster u ON t.LastModifiedBy = CAST(u.UserId AS VARCHAR(50));
UPDATE t SET createdBy = u.UserName
FROM dbo.RateListMaster t JOIN dbo.UserMaster u ON t.createdBy = CAST(u.UserId AS VARCHAR(50));
UPDATE t SET modifiedBy = u.UserName
FROM dbo.RateListMaster t JOIN dbo.UserMaster u ON t.modifiedBy = CAST(u.UserId AS VARCHAR(50));
GO
