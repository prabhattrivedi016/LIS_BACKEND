-- dbo.DepartmentOptionMaster: the "Report Format" and "Department Head" dropdowns of Department Master
--   (optionType 'reportFormat' / 'head'); optionName is unique per type.
-- dbo.DepartmentMaster: lab departments (Haematology, Biochemistry, ...), shared by every center:
--   departmentName and departmentCode are unique; reportFormatId / headId = DepartmentOptionMaster
--   (names copied by the SP); print flags are 1 / 0.
--   createdBy / modifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.DepartmentOptionMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DepartmentOptionMaster
    (
        optionId   INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DepartmentOptionMaster PRIMARY KEY,
        optionType VARCHAR(20)      NOT NULL
            CONSTRAINT CK_DepartmentOptionMaster_type CHECK (optionType IN ('reportFormat', 'head')),
        optionName VARCHAR(100)     NOT NULL,
        isActive   BIT              NOT NULL
            CONSTRAINT DF_DepartmentOptionMaster_isActive DEFAULT (1),
        createdBy  VARCHAR(50)      NULL,
        createdOn  DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DepartmentOptionMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy VARCHAR(50)      NULL,
        modifiedOn DATETIME2(0)     NULL,
        uniqueId   UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DepartmentOptionMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DepartmentOptionMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DepartmentOptionMaster_type_name UNIQUE (optionType, optionName)
    );
END
GO

IF OBJECT_ID('dbo.DepartmentMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DepartmentMaster
    (
        departmentId        INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DepartmentMaster PRIMARY KEY,
        departmentName      VARCHAR(100)     NOT NULL,
        departmentCode      VARCHAR(10)      NOT NULL,
        reportFormatId      INT              NULL
            CONSTRAINT FK_DepartmentMaster_reportFormat REFERENCES dbo.DepartmentOptionMaster (optionId),
        reportFormat        VARCHAR(100)     NULL,
        headId              INT              NULL
            CONSTRAINT FK_DepartmentMaster_head REFERENCES dbo.DepartmentOptionMaster (optionId),
        head                VARCHAR(100)     NULL,
        printOnSeparatePage BIT              NOT NULL
            CONSTRAINT DF_DepartmentMaster_printOnSeparatePage DEFAULT (1),
        printPatientPhoto   BIT              NOT NULL
            CONSTRAINT DF_DepartmentMaster_printPatientPhoto DEFAULT (1),
        reportFooterNote    VARCHAR(500)     NULL,
        isActive            BIT              NOT NULL
            CONSTRAINT DF_DepartmentMaster_isActive DEFAULT (1),
        createdBy           VARCHAR(50)      NULL,
        createdOn           DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DepartmentMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy          VARCHAR(50)      NULL,
        modifiedOn          DATETIME2(0)     NULL,
        uniqueId            UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DepartmentMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DepartmentMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DepartmentMaster_name UNIQUE (departmentName),
        CONSTRAINT UQ_DepartmentMaster_code UNIQUE (departmentCode)
    );
END
GO
