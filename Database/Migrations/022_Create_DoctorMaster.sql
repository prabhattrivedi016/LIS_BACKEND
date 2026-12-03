-- dbo.DoctorMaster: Doctor Master (Add / Update Doctor).
--   centerId          = the center (branch) the doctor was created in
--   titleId / title   = dbo.PickListMaster (name 'title'); title copied by the SP
--   gender            = a dbo.PickListMaster value (name 'gender'), e.g. 'Male'
--   specializationId / specialization = dbo.DoctorSpecializationMaster (name copied)
--   departmentId / department         = dbo.DoctorDepartmentMaster (name copied)
--   sendReportCopyVia = dbo.SendReportCopyMaster ids, comma separated, e.g. '1,3'
--   activeInCenters   = dbo.CenterMaster ids, comma separated, e.g. '1,4'
--   doctorPhoto / doctorSignature = base64 data URLs
--   isCreateLogin = 1: the doctor has userName + passwordHash (PBKDF2, never returned)
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once. The filtered index needs QUOTED_IDENTIFIER ON
-- (also when creating the SPs that write here: sqlcmd -I).

SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.DoctorMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DoctorMaster
    (
        doctorId            INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DoctorMaster PRIMARY KEY,
        centerId            INT              NOT NULL,
        titleId             INT              NOT NULL,
        title               VARCHAR(20)      NULL,
        doctorName          VARCHAR(100)     NOT NULL,
        gender              VARCHAR(10)      NOT NULL,
        dob                 DATE             NULL,
        contact             VARCHAR(10)      NOT NULL,
        email               VARCHAR(150)     NULL,
        address             VARCHAR(250)     NULL,
        specializationId    INT              NOT NULL,
        specialization      VARCHAR(100)     NULL,
        departmentId        INT              NOT NULL,
        department          VARCHAR(100)     NULL,
        canApproveLabReport BIT              NOT NULL
            CONSTRAINT DF_DoctorMaster_canApproveLabReport DEFAULT (0),
        isActive            BIT              NOT NULL
            CONSTRAINT DF_DoctorMaster_isActive DEFAULT (1),
        sendReportCopyVia   VARCHAR(500)     NULL,
        doctorPhoto         VARCHAR(MAX)     NULL,
        doctorSignature     VARCHAR(MAX)     NULL,
        activeInCenters     VARCHAR(1000)    NULL,
        isCreateLogin       BIT              NOT NULL
            CONSTRAINT DF_DoctorMaster_isCreateLogin DEFAULT (0),
        userName            VARCHAR(50)      NULL,
        passwordHash        VARCHAR(255)     NULL,
        createdBy           VARCHAR(50)      NULL,
        createdOn           DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DoctorMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy      VARCHAR(50)      NULL,
        lastModifiedOn      DATETIME2(0)     NULL,
        uniqueId            UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DoctorMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DoctorMaster_uniqueId UNIQUE (uniqueId)
    );
END
GO

-- a login user name is unique among doctors (doctors without a login have NULL)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DoctorMaster_userName')
    CREATE UNIQUE INDEX UX_DoctorMaster_userName
        ON dbo.DoctorMaster (userName) WHERE userName IS NOT NULL;
GO
