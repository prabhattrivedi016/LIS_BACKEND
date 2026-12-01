CREATE OR ALTER PROCEDURE dbo.usp_CreateLoginSession
    @UserId           INT,
    @CenterId         INT,
    @IsMultiLogin     BIT,              -- 1 = other live sessions are left alone
    @ForceLogout      BIT,              -- isMultiLogin = 0: 1 = end the other live sessions first
    @RefreshTokenHash VARCHAR(100),
    @RefreshTokenDays INT,
    @Latitude         DECIMAL(9, 6)  = NULL,
    @Longitude        DECIMAL(9, 6)  = NULL,
    @Location         NVARCHAR(500)  = NULL,
    @IpAddress        VARCHAR(45)    = NULL,
    @UserAgent        NVARCHAR(500)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SessionId, LoginHistoryId, ForcedLogoutCount, RefreshTokenExpiresOn
        Result  1 = session created (SessionId generated here by NEWID, unique)
        Result -1 = isMultiLogin = 0, a live session exists and @ForceLogout = 0 (nothing changed)
    */
    DECLARE @Forced INT = 0;
    DECLARE @New TABLE (loginHistoryId INT, sessionId UNIQUEIDENTIFIER, refreshTokenExpiresOn DATETIME2(0));

    BEGIN TRY
        BEGIN TRAN;

        IF @IsMultiLogin = 0
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.LoginHistoryMaster WITH (UPDLOCK, HOLDLOCK)
                       WHERE userId = @UserId AND isActive = 1)
            BEGIN
                IF @ForceLogout = 0
                BEGIN
                    COMMIT;
                    SELECT -1 AS Result, CAST(NULL AS UNIQUEIDENTIFIER) AS SessionId,
                           0 AS LoginHistoryId, 0 AS ForcedLogoutCount,
                           CAST(NULL AS DATETIME2(0)) AS RefreshTokenExpiresOn;
                    RETURN;
                END

                UPDATE dbo.LoginHistoryMaster
                SET isActive = 0, logoutOn = SYSDATETIME(), logoutType = 'Forced',
                    refreshTokenHash = NULL, modifiedOn = SYSDATETIME()
                WHERE userId = @UserId AND isActive = 1;

                SET @Forced = @@ROWCOUNT;
            END
        END

        INSERT INTO dbo.LoginHistoryMaster
            (userId, centerId, refreshTokenHash, refreshTokenExpiresOn,
             latitude, longitude, location, ipAddress, userAgent)
        OUTPUT inserted.loginHistoryId, inserted.sessionId, inserted.refreshTokenExpiresOn INTO @New
        VALUES
            (@UserId, @CenterId, @RefreshTokenHash, DATEADD(DAY, @RefreshTokenDays, SYSDATETIME()),
             @Latitude, @Longitude, @Location, @IpAddress, @UserAgent);

        COMMIT;

        SELECT 1 AS Result, sessionId AS SessionId, loginHistoryId AS LoginHistoryId,
               @Forced AS ForcedLogoutCount, refreshTokenExpiresOn AS RefreshTokenExpiresOn
        FROM @New;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
