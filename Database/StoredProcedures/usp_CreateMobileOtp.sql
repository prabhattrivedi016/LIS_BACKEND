CREATE OR ALTER PROCEDURE dbo.usp_CreateMobileOtp
    @Mobile             VARCHAR(10),
    @Purpose            VARCHAR(30),
    @OtpHash            VARCHAR(100),
    @ExpiresInSeconds   INT,
    @ResendAfterSeconds INT,           -- minimum gap between two OTPs for the same mobile + purpose
    @ModifiedBy         VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, RetryAfterSeconds
        Result  1 = OTP saved (older unused OTPs of the mobile + purpose are closed)
        Result -1 = an OTP was sent less than @ResendAfterSeconds ago (RetryAfterSeconds = wait)
    */
    DECLARE @LastCreatedOn DATETIME2(0), @Wait INT = 0;

    BEGIN TRAN;

    SELECT @LastCreatedOn = MAX(createdOn)
    FROM dbo.MobileOtpMaster WITH (UPDLOCK, HOLDLOCK)
    WHERE mobile = @Mobile AND purpose = @Purpose;

    IF @LastCreatedOn IS NOT NULL
        SET @Wait = @ResendAfterSeconds - DATEDIFF(SECOND, @LastCreatedOn, SYSDATETIME());

    IF @Wait > 0
    BEGIN
        COMMIT;
        SELECT -1 AS Result, @Wait AS RetryAfterSeconds;
        RETURN;
    END

    UPDATE dbo.MobileOtpMaster
    SET isUsed = 1, lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
    WHERE mobile = @Mobile AND purpose = @Purpose AND isUsed = 0;

    INSERT INTO dbo.MobileOtpMaster (mobile, purpose, otpHash, expiresOn, createdBy)
    VALUES (@Mobile, @Purpose, @OtpHash, DATEADD(SECOND, @ExpiresInSeconds, SYSDATETIME()), @ModifiedBy);

    COMMIT;

    SELECT 1 AS Result, 0 AS RetryAfterSeconds;
END
