-- dbo.ReferLabMaster: refer (outsource) labs of a center (Refer Lab Master).
--   centerId = the center (branch) the refer lab belongs to; referLabName is unique within it.
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.ReferLabMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReferLabMaster
    (
        referLabId     INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ReferLabMaster PRIMARY KEY,
        centerId       INT              NOT NULL,
        referLabName   VARCHAR(150)     NOT NULL,
        contactPerson  VARCHAR(100)     NULL,
        contactNumber  VARCHAR(10)      NULL,
        address        VARCHAR(250)     NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_ReferLabMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_ReferLabMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_ReferLabMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_ReferLabMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_ReferLabMaster_center_name UNIQUE (centerId, referLabName)
    );
END
GO
