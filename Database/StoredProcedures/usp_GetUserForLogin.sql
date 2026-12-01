CREATE OR ALTER PROCEDURE dbo.usp_GetUserForLogin
    @UserName VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- 0 or 1 row. PasswordHash is returned ONLY to the login service, which verifies it
    -- and never sends it to the client. LoginTypeName = PickListMaster value (withoutOTP / withOTP).
    SELECT
        u.UserId, u.UserName, u.Name, u.PasswordHash,
        CAST(u.IsActive AS INT)          AS IsActive,
        CAST(u.IsMultiLogin AS INT)      AS IsMultiLogin,
        u.LoginType, pl.value            AS LoginTypeName,
        u.Contact, u.Email,
        CAST(u.IsContactVerified AS INT) AS IsContactVerified,
        CAST(u.IsEmailVerified AS INT)   AS IsEmailVerified,
        u.ActiveInCenters
    FROM dbo.UserMaster u
    LEFT JOIN dbo.PickListMaster pl ON pl.id = u.LoginType AND pl.name = 'loginType'
    WHERE u.UserName = @UserName;
END
