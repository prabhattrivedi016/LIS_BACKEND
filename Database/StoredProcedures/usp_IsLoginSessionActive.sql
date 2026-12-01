CREATE OR ALTER PROCEDURE dbo.usp_IsLoginSessionActive
    @SessionId UNIQUEIDENTIFIER,
    @UserId    INT                       -- the token's user: the session must be theirs
AS
BEGIN
    SET NOCOUNT ON;

    -- 1 = the session is live; 0 = logged out (manual / forced), unknown, or another user's.
    -- Checked for every request that carries an access token, so a forced-out
    -- session's token stops working at once. Covered by IX_LoginHistoryMaster_sessionId_userId.
    SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.LoginHistoryMaster
                                  WHERE sessionId = @SessionId AND userId = @UserId AND isActive = 1)
                     THEN 1 ELSE 0 END AS INT) AS IsActive;
END
