-- Creates dbo.SalesMaster: the sales persons (sales executives) of a center.
-- mobile / email are optional ('' = none); isMobileVerified / isEmailVerified = verified by OTP
-- (always 0 for an empty value, set by the SP).
-- createdBy / modifiedBy = userName of the logged-in user (from the access token);
-- ipAddress = client IP of the last save.
-- salesCode is unique per center. Safe to run more than once.

IF OBJECT_ID('dbo.SalesMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SalesMaster
    (
        salesId          INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_SalesMaster PRIMARY KEY,
        centerId         INT              NOT NULL,
        salesCode        VARCHAR(20)      NOT NULL,
        salesName        VARCHAR(100)     NOT NULL,
        mobile           VARCHAR(10)      NOT NULL
            CONSTRAINT DF_SalesMaster_mobile DEFAULT (''),
        email            VARCHAR(100)     NOT NULL
            CONSTRAINT DF_SalesMaster_email DEFAULT (''),
        isMobileVerified BIT              NOT NULL
            CONSTRAINT DF_SalesMaster_isMobileVerified DEFAULT (0),
        isEmailVerified  BIT              NOT NULL
            CONSTRAINT DF_SalesMaster_isEmailVerified DEFAULT (0),
        isActive         BIT              NOT NULL
            CONSTRAINT DF_SalesMaster_isActive DEFAULT (1),
        createdBy        VARCHAR(50)      NULL,
        createdOn        DATETIME2(0)     NOT NULL
            CONSTRAINT DF_SalesMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy       VARCHAR(50)      NULL,
        modifiedOn       DATETIME2(0)     NULL,
        ipAddress        VARCHAR(45)      NULL,
        uniqueId         UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_SalesMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_SalesMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_SalesMaster_centerId_salesCode UNIQUE (centerId, salesCode)
    );
END
GO
