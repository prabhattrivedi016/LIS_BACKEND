CREATE OR ALTER PROCEDURE dbo.usp_GetActiveLoginSessions
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- The user's live sessions: shown on the login page of a single-login (isMultiLogin = 0)
    -- user as "already logged in on another device". Uses IX_LoginHistoryMaster_userId_isActive.
    SELECT h.sessionId, h.centerId, c.centerName, h.loginOn, h.location
    FROM dbo.LoginHistoryMaster h
    LEFT JOIN dbo.CenterMaster c ON c.centerId = h.centerId
    WHERE h.userId = @UserId AND h.isActive = 1
    ORDER BY h.loginOn DESC;
END
