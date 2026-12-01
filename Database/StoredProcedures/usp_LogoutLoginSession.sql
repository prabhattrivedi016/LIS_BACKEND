CREATE OR ALTER PROCEDURE dbo.usp_LogoutLoginSession
    @SessionId  UNIQUEIDENTIFIER,
    @UserId     INT,                     -- the session must belong to this user
    @LogoutType VARCHAR(20) = 'Manual'
AS
BEGIN
    SET NOCOUNT ON;

    -- Seeks IX_LoginHistoryMaster_sessionId_userId.
    UPDATE dbo.LoginHistoryMaster
    SET isActive = 0, logoutOn = SYSDATETIME(), logoutType = @LogoutType,
        refreshTokenHash = NULL, modifiedOn = SYSDATETIME()
    WHERE sessionId = @SessionId AND userId = @UserId AND isActive = 1;

    -- 1 = logged out, 0 = no live session with that id for that user
    SELECT @@ROWCOUNT AS RowsAffected;
END
