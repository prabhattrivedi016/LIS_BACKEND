CREATE OR ALTER PROCEDURE dbo.usp_RefreshLoginSession
    @SessionId           UNIQUEIDENTIFIER,
    @RefreshTokenHash    VARCHAR(100),     -- hash of the refresh token the client sent
    @NewRefreshTokenHash VARCHAR(100),     -- hash of the new (rotated) refresh token
    @RefreshTokenDays    INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Rotates the refresh token of a live session. Returns one row:
        Result, UserId, UserName, CenterId, RefreshTokenExpiresOn
        Result  1 = rotated
        Result -1 = no such session, or it has been logged out (manual / forced)
        Result -2 = refresh token wrong or expired
    */
    DECLARE @UserId INT, @CenterId INT, @Hash VARCHAR(100), @ExpiresOn DATETIME2(0),
            @IsActive BIT, @NewExpiresOn DATETIME2(0) = DATEADD(DAY, @RefreshTokenDays, SYSDATETIME());

    BEGIN TRAN;

    SELECT @UserId = userId, @CenterId = centerId, @Hash = refreshTokenHash,
           @ExpiresOn = refreshTokenExpiresOn, @IsActive = isActive
    FROM dbo.LoginHistoryMaster WITH (UPDLOCK, HOLDLOCK)
    WHERE sessionId = @SessionId;

    IF @UserId IS NULL OR @IsActive = 0
    BEGIN
        COMMIT;
        SELECT -1 AS Result, 0 AS UserId, CAST(NULL AS VARCHAR(50)) AS UserName, 0 AS CenterId,
               CAST(NULL AS DATETIME2(0)) AS RefreshTokenExpiresOn;
        RETURN;
    END

    IF @Hash IS NULL OR @Hash <> @RefreshTokenHash OR @ExpiresOn < SYSDATETIME()
    BEGIN
        COMMIT;
        SELECT -2 AS Result, 0 AS UserId, CAST(NULL AS VARCHAR(50)) AS UserName, 0 AS CenterId,
               CAST(NULL AS DATETIME2(0)) AS RefreshTokenExpiresOn;
        RETURN;
    END

    UPDATE dbo.LoginHistoryMaster
    SET refreshTokenHash = @NewRefreshTokenHash,
        refreshTokenExpiresOn = @NewExpiresOn,
        modifiedOn = SYSDATETIME()
    WHERE sessionId = @SessionId;

    COMMIT;

    SELECT 1 AS Result, u.UserId, u.UserName, @CenterId AS CenterId, @NewExpiresOn AS RefreshTokenExpiresOn
    FROM dbo.UserMaster u
    WHERE u.UserId = @UserId;
END
