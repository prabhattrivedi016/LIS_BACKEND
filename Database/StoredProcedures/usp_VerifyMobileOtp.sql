CREATE OR ALTER PROCEDURE dbo.usp_VerifyMobileOtp
    @Mobile      VARCHAR(10),
    @Purpose     VARCHAR(30),
    @OtpHash     VARCHAR(100),
    @MaxAttempts INT,
    @ModifiedBy  VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Checks the latest unused OTP of the mobile + purpose. Returns one row: Result
        Result  1 = correct: OTP closed, isVerified = 1
        Result -1 = no OTP, or it has expired (send a new one)
        Result -2 = wrong OTP (attempt counted)
        Result -3 = too many wrong attempts (OTP closed, send a new one)
    */
    DECLARE @OtpId INT, @Hash VARCHAR(100), @ExpiresOn DATETIME2(0), @Attempts INT, @Result INT;

    BEGIN TRAN;

    SELECT TOP (1)
        @OtpId = mobileOtpId, @Hash = otpHash, @ExpiresOn = expiresOn, @Attempts = attemptCount
    FROM dbo.MobileOtpMaster WITH (UPDLOCK, HOLDLOCK)
    WHERE mobile = @Mobile AND purpose = @Purpose AND isUsed = 0
    ORDER BY mobileOtpId DESC;

    IF @OtpId IS NULL OR @ExpiresOn < SYSDATETIME()
        SET @Result = -1;
    ELSE IF @Attempts >= @MaxAttempts
    BEGIN
        UPDATE dbo.MobileOtpMaster
        SET isUsed = 1, lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
        WHERE mobileOtpId = @OtpId;
        SET @Result = -3;
    END
    ELSE IF @Hash <> @OtpHash
    BEGIN
        UPDATE dbo.MobileOtpMaster
        SET attemptCount   = attemptCount + 1,
            isUsed         = CASE WHEN attemptCount + 1 >= @MaxAttempts THEN 1 ELSE 0 END,
            lastModifiedBy = @ModifiedBy,
            lastModifiedOn = SYSDATETIME()
        WHERE mobileOtpId = @OtpId;
        SET @Result = CASE WHEN @Attempts + 1 >= @MaxAttempts THEN -3 ELSE -2 END;
    END
    ELSE
    BEGIN
        UPDATE dbo.MobileOtpMaster
        SET isUsed = 1, isVerified = 1, verifiedOn = SYSDATETIME(),
            lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
        WHERE mobileOtpId = @OtpId;
        SET @Result = 1;
    END

    COMMIT;

    SELECT @Result AS Result;
END
