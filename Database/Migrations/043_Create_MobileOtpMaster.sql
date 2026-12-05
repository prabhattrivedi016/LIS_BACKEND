-- Mobile number OTPs (api/User/sendOtp, api/User/verifyOtp): verifies a mobile number typed in a form
-- (e.g. Sales Master / Field Boy "verified by OTP"), unlike dbo.LoginOtpMaster which is tied to a login user.
--   purpose = the form / flow that asked for it ('salesMaster', 'fieldBoy', 'general' ...), so OTPs of
--   different forms for the same number never replace each other.
-- Only an HMAC hash of the OTP is stored. Audit columns as every table (trigger: migration 999).
-- Safe to run more than once.

IF OBJECT_ID('dbo.MobileOtpMaster', 'U') IS NULL
CREATE TABLE dbo.MobileOtpMaster
(
    mobileOtpId    INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_MobileOtpMaster PRIMARY KEY,
    mobile         VARCHAR(10)      NOT NULL,
    purpose        VARCHAR(30)      NOT NULL,
    otpHash        VARCHAR(100)     NOT NULL,   -- HMAC-SHA256 (base64) of mobile:purpose:otp
    expiresOn      DATETIME2(0)     NOT NULL,
    attemptCount   INT              NOT NULL CONSTRAINT DF_MobileOtpMaster_attemptCount DEFAULT (0),
    isUsed         BIT              NOT NULL CONSTRAINT DF_MobileOtpMaster_isUsed DEFAULT (0),     -- verified, closed or replaced
    isVerified     BIT              NOT NULL CONSTRAINT DF_MobileOtpMaster_isVerified DEFAULT (0), -- 1 = the right OTP was entered
    verifiedOn     DATETIME2(0)     NULL,
    createdBy      VARCHAR(50)      NULL,
    createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_MobileOtpMaster_createdOn DEFAULT (SYSDATETIME()),
    lastModifiedBy VARCHAR(50)      NULL,
    lastModifiedOn DATETIME2(0)     NULL,
    ipAddress      VARCHAR(45)      NULL,
    uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_MobileOtpMaster_uniqueId DEFAULT (NEWID()),
    CONSTRAINT UQ_MobileOtpMaster_uniqueId UNIQUE (uniqueId)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MobileOtpMaster_mobile_purpose'
               AND object_id = OBJECT_ID('dbo.MobileOtpMaster'))
    CREATE INDEX IX_MobileOtpMaster_mobile_purpose ON dbo.MobileOtpMaster (mobile, purpose, isUsed);
GO
