-- dbo.FieldBoyShiftMaster: working shifts of home-collection field boys (e.g. 06:00-14:00),
--   shared by every center; a start-end pair is unique.
-- dbo.FieldBoyMaster: the field boys of a center (Field Boy Master), same shape as dbo.SalesMaster:
--   fieldBoyCode is unique per center; mobile is required, email optional ('' = none);
--   isMobileVerified / isEmailVerified = verified by OTP, isVehicleVerified = registration lookup
--   (always 0 for an empty value, set by the SP); servicePincodes = 6 digit pincodes, "400601,400602";
--   shiftId = dbo.FieldBoyShiftMaster (optional).
--   createdBy / modifiedBy = userName of the logged-in user (from the access token);
--   ipAddress = client IP of the last save.
-- Safe to run more than once.

IF OBJECT_ID('dbo.FieldBoyShiftMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FieldBoyShiftMaster
    (
        shiftId    INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_FieldBoyShiftMaster PRIMARY KEY,
        startTime  TIME(0)          NOT NULL,
        endTime    TIME(0)          NOT NULL,
        isActive   BIT              NOT NULL
            CONSTRAINT DF_FieldBoyShiftMaster_isActive DEFAULT (1),
        createdBy  VARCHAR(50)      NULL,
        createdOn  DATETIME2(0)     NOT NULL
            CONSTRAINT DF_FieldBoyShiftMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy VARCHAR(50)      NULL,
        modifiedOn DATETIME2(0)     NULL,
        uniqueId   UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_FieldBoyShiftMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_FieldBoyShiftMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_FieldBoyShiftMaster_times UNIQUE (startTime, endTime)
    );
END
GO

IF OBJECT_ID('dbo.FieldBoyMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FieldBoyMaster
    (
        fieldBoyId        INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_FieldBoyMaster PRIMARY KEY,
        centerId          INT              NOT NULL,
        fieldBoyCode      VARCHAR(20)      NOT NULL,
        fullName          VARCHAR(100)     NOT NULL,
        mobile            VARCHAR(10)      NOT NULL,
        email             VARCHAR(100)     NOT NULL
            CONSTRAINT DF_FieldBoyMaster_email DEFAULT (''),
        isMobileVerified  BIT              NOT NULL
            CONSTRAINT DF_FieldBoyMaster_isMobileVerified DEFAULT (0),
        isEmailVerified   BIT              NOT NULL
            CONSTRAINT DF_FieldBoyMaster_isEmailVerified DEFAULT (0),
        servicePincodes   VARCHAR(500)     NULL,
        vehicleNumber     VARCHAR(15)      NOT NULL
            CONSTRAINT DF_FieldBoyMaster_vehicleNumber DEFAULT (''),
        isVehicleVerified BIT              NOT NULL
            CONSTRAINT DF_FieldBoyMaster_isVehicleVerified DEFAULT (0),
        idProof           VARCHAR(50)      NULL,
        maxVisitsPerDay   INT              NULL,
        shiftId           INT              NULL
            CONSTRAINT FK_FieldBoyMaster_shift REFERENCES dbo.FieldBoyShiftMaster (shiftId),
        isActive          BIT              NOT NULL
            CONSTRAINT DF_FieldBoyMaster_isActive DEFAULT (1),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL
            CONSTRAINT DF_FieldBoyMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy        VARCHAR(50)      NULL,
        modifiedOn        DATETIME2(0)     NULL,
        ipAddress         VARCHAR(45)      NULL,
        uniqueId          UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_FieldBoyMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_FieldBoyMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_FieldBoyMaster_centerId_code UNIQUE (centerId, fieldBoyCode)
    );
END
GO
