-- Logout and the per-request session check look a session up by sessionId AND userId
-- (both from the access token) and read isActive. This index answers both without touching
-- the table rows (isActive is included). Existing indexes stay:
--   UQ_LoginHistoryMaster_sessionId          (sessionId)          unique
--   IX_LoginHistoryMaster_userId_isActive    (userId, isActive)   single-login "end my other sessions"
-- Safe to run more than once.

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_LoginHistoryMaster_sessionId_userId'
                 AND object_id = OBJECT_ID('dbo.LoginHistoryMaster'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_LoginHistoryMaster_sessionId_userId
        ON dbo.LoginHistoryMaster (sessionId, userId)
        INCLUDE (isActive);
END
GO
