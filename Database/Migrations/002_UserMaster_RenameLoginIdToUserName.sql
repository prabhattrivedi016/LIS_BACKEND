-- Renames dbo.UserMaster.LoginId to UserName (the name typed on the login page).
-- The unique constraint is renamed to match. Safe to run more than once.

IF COL_LENGTH('dbo.UserMaster', 'LoginId') IS NOT NULL
   AND COL_LENGTH('dbo.UserMaster', 'UserName') IS NULL
BEGIN
    EXEC sp_rename 'dbo.UserMaster.LoginId', 'UserName', 'COLUMN';
END
GO

IF OBJECT_ID('dbo.UQ_UserMaster_LoginId', 'UQ') IS NOT NULL
BEGIN
    EXEC sp_rename 'dbo.UQ_UserMaster_LoginId', 'UQ_UserMaster_UserName', 'OBJECT';
END
GO
