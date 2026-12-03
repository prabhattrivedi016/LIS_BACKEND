-- dbo.ReferDoctorMaster: Refer Doctor Master (Add / Update Refer Doctor).
--   centerId        = the center (branch) the refer doctor belongs to
--   titleId / title = dbo.PickListMaster (name 'title'); title copied by the SP
--   proId / proName = dbo.ProMaster of the same center (optional); proName copied by the SP
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.ReferDoctorMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReferDoctorMaster
    (
        referDoctorId  INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ReferDoctorMaster PRIMARY KEY,
        centerId       INT              NOT NULL,
        titleId        INT              NOT NULL,
        title          VARCHAR(20)      NULL,
        doctorName     VARCHAR(100)     NOT NULL,
        contact        VARCHAR(10)      NULL,
        clinicName     VARCHAR(150)     NULL,
        address        VARCHAR(250)     NULL,
        proId          INT              NULL,
        proName        VARCHAR(100)     NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_ReferDoctorMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_ReferDoctorMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_ReferDoctorMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_ReferDoctorMaster_uniqueId UNIQUE (uniqueId)
    );
END
GO
