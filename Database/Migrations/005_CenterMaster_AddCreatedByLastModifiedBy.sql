-- Adds dbo.CenterMaster.createdBy / lastModifiedBy: UserId (dbo.UserMaster) of the user who
-- created / last changed the center. Same type as UserMaster.CreatedBy / LastModifiedBy.
-- Existing rows get NULL. Safe to run more than once.

IF COL_LENGTH('dbo.CenterMaster', 'createdBy') IS NULL
BEGIN
    ALTER TABLE dbo.CenterMaster ADD createdBy INT NULL;
END
GO

IF COL_LENGTH('dbo.CenterMaster', 'lastModifiedBy') IS NULL
BEGIN
    ALTER TABLE dbo.CenterMaster ADD lastModifiedBy INT NULL;
END
GO
