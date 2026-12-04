-- First center + first admin user for a NEW installation, so someone can log in
-- (every Admin API needs a token, so the first user can't be created through the API).
-- Run by Database\Deploy.ps1 when -AdminUserName / -AdminPassword are given.
-- Does nothing if UserMaster already has a user.
--
-- sqlcmd variables (set by Deploy.ps1):
--   $(AdminUserName)      login name (validated by Deploy.ps1: letters, digits, . _ - @)
--   $(AdminPasswordHash)  ASP.NET Core PasswordHasher v3 hash (base64), computed by Deploy.ps1
--   $(CenterName)         name of the first center

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.UserMaster)
BEGIN
    PRINT 'UserMaster already has users - first admin not created.';
    RETURN;
END

BEGIN TRAN;

DECLARE @CenterId INT = (SELECT TOP (1) centerId FROM dbo.CenterMaster ORDER BY centerId);

IF @CenterId IS NULL
BEGIN
    INSERT INTO dbo.CenterMaster (centerName, centerCode, centerType, isActive, createdBy)
    VALUES (N'$(CenterName)', 'MAIN',
            (SELECT id FROM dbo.PickListMaster WHERE name = 'centerType' AND value = 'Home Center'),
            1, '$(AdminUserName)');

    SET @CenterId = CAST(SCOPE_IDENTITY() AS INT);
END

INSERT INTO dbo.UserMaster
    (Name, Gender, UserName, PasswordHash, LoginType, IsActive, IsMultiLogin, ActiveInCenters, CreatedBy)
VALUES
    (N'Administrator', 'Other', '$(AdminUserName)', '$(AdminPasswordHash)',
     (SELECT id FROM dbo.PickListMaster WHERE name = 'loginType' AND value = 'withoutOTP'),
     1, 1, CAST(@CenterId AS VARCHAR(20)), '$(AdminUserName)');

COMMIT;

PRINT 'Created first admin user ''$(AdminUserName)'' for center ' + CAST(@CenterId AS VARCHAR(20)) + '.';
