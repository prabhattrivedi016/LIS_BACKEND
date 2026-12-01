CREATE OR ALTER PROCEDURE dbo.usp_ForceLogoutUserSessions
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- The user chose "Force logout" on the login page: end every live session of theirs
    -- (their access tokens stop working at once, refresh tokens are cleared).
    UPDATE dbo.LoginHistoryMaster
    SET isActive = 0, logoutOn = SYSDATETIME(), logoutType = 'Forced',
        refreshTokenHash = NULL, modifiedOn = SYSDATETIME()
    WHERE userId = @UserId AND isActive = 1;

    -- number of sessions logged out (0 = there was none)
    SELECT @@ROWCOUNT AS RowsAffected;
END
