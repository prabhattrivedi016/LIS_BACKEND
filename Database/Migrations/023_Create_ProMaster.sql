-- dbo.ProMaster: PROs (public relations officers) of a center, the "PRO Name" dropdown of
-- Refer Doctor Master. proName is unique within a center; contact is a 10 digit number.
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.ProMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProMaster
    (
        proId          INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ProMaster PRIMARY KEY,
        centerId       INT              NOT NULL,
        proName        VARCHAR(100)     NOT NULL,
        contact        VARCHAR(10)      NOT NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_ProMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_ProMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_ProMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_ProMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_ProMaster_center_proName UNIQUE (centerId, proName)
    );
END
GO
