-- dbo.DoctorSpecializationMaster / dbo.DoctorDepartmentMaster: the Specialization and Department
-- dropdowns of Doctor Master (Add / Update Doctor). Names are unique in each table.
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.DoctorSpecializationMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DoctorSpecializationMaster
    (
        specializationId   INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DoctorSpecializationMaster PRIMARY KEY,
        specializationName VARCHAR(100)     NOT NULL,
        isActive           BIT              NOT NULL
            CONSTRAINT DF_DoctorSpecializationMaster_isActive DEFAULT (1),
        createdBy          VARCHAR(50)      NULL,
        createdOn          DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DoctorSpecializationMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy     VARCHAR(50)      NULL,
        lastModifiedOn     DATETIME2(0)     NULL,
        uniqueId           UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DoctorSpecializationMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DoctorSpecializationMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DoctorSpecializationMaster_name UNIQUE (specializationName)
    );
END
GO

IF OBJECT_ID('dbo.DoctorDepartmentMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DoctorDepartmentMaster
    (
        departmentId   INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DoctorDepartmentMaster PRIMARY KEY,
        departmentName VARCHAR(100)     NOT NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_DoctorDepartmentMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DoctorDepartmentMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DoctorDepartmentMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DoctorDepartmentMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DoctorDepartmentMaster_name UNIQUE (departmentName)
    );
END
GO
