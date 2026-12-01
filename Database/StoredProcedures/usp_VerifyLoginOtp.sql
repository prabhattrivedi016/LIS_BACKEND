CREATE OR ALTER PROCEDURE dbo.usp_VerifyLoginOtp
    @UserId      INT,
    @CenterId    INT,
    @OtpHash     VARCHAR(100),
    @MaxAttempts INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Checks the user's latest unused OTP for this center. Returns one row: Result
        Result  1 = correct: OTP marked used, UserMaster.IsContactVerified set to 1
        Result -1 = no OTP, or it has expired (send a new one)
        Result -2 = wrong OTP (attempt counted)
        Result -3 = too many wrong attempts (OTP closed, send a new one)
    */
    DECLARE @OtpId INT, @Hash VARCHAR(100), @ExpiresOn DATETIME2(0), @Attempts INT, @Result INT;

    BEGIN TRAN;

    SELECT TOP (1)
        @OtpId = loginOtpId, @Hash = otpHash, @ExpiresOn = expiresOn, @Attempts = attemptCount
    FROM dbo.LoginOtpMaster WITH (UPDLOCK, HOLDLOCK)
    WHERE userId = @UserId AND centerId = @CenterId AND isUsed = 0
    ORDER BY loginOtpId DESC;

    IF @OtpId IS NULL OR @ExpiresOn < SYSDATETIME()
        SET @Result = -1;
    ELSE IF @Attempts >= @MaxAttempts
    BEGIN
        UPDATE dbo.LoginOtpMaster SET isUsed = 1, modifiedOn = SYSDATETIME() WHERE loginOtpId = @OtpId;
        SET @Result = -3;
    END
    ELSE IF @Hash <> @OtpHash
    BEGIN
        UPDATE dbo.LoginOtpMaster
        SET attemptCount = attemptCount + 1,
            isUsed       = CASE WHEN attemptCount + 1 >= @MaxAttempts THEN 1 ELSE 0 END,
            modifiedOn   = SYSDATETIME()
        WHERE loginOtpId = @OtpId;
        SET @Result = CASE WHEN @Attempts + 1 >= @MaxAttempts THEN -3 ELSE -2 END;
    END
    ELSE
    BEGIN
        UPDATE dbo.LoginOtpMaster SET isUsed = 1, modifiedOn = SYSDATETIME() WHERE loginOtpId = @OtpId;
        UPDATE dbo.UserMaster SET IsContactVerified = 1 WHERE UserId = @UserId AND IsContactVerified = 0;
        SET @Result = 1;
    END

    COMMIT;

    SELECT @Result AS Result;
END
