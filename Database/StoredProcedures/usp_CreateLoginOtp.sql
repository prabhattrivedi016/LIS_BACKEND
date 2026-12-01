CREATE OR ALTER PROCEDURE dbo.usp_CreateLoginOtp
    @UserId          INT,
    @CenterId        INT,
    @Contact         VARCHAR(10),
    @OtpHash         VARCHAR(100),
    @ExpiresInSeconds INT,
    @ResendAfterSeconds INT          -- minimum gap between two OTPs for the same user
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, RetryAfterSeconds
        Result  1 = OTP saved (older unused OTPs of the user are marked used)
        Result -1 = an OTP was sent less than @ResendAfterSeconds ago (RetryAfterSeconds = wait)
    */
    DECLARE @LastCreatedOn DATETIME2(0), @Wait INT = 0;

    BEGIN TRAN;

    SELECT @LastCreatedOn = MAX(createdOn)
    FROM dbo.LoginOtpMaster WITH (UPDLOCK, HOLDLOCK)
    WHERE userId = @UserId;

    IF @LastCreatedOn IS NOT NULL
        SET @Wait = @ResendAfterSeconds - DATEDIFF(SECOND, @LastCreatedOn, SYSDATETIME());

    IF @Wait > 0
    BEGIN
        COMMIT;
        SELECT -1 AS Result, @Wait AS RetryAfterSeconds;
        RETURN;
    END

    UPDATE dbo.LoginOtpMaster
    SET isUsed = 1, modifiedOn = SYSDATETIME()
    WHERE userId = @UserId AND isUsed = 0;

    INSERT INTO dbo.LoginOtpMaster (userId, centerId, contact, otpHash, expiresOn)
    VALUES (@UserId, @CenterId, @Contact, @OtpHash,
            DATEADD(SECOND, @ExpiresInSeconds, SYSDATETIME()));

    COMMIT;

    SELECT 1 AS Result, 0 AS RetryAfterSeconds;
END
