-- Lab Master (Lab controller), shared by every center:
--   dbo.SampleContainerColorMaster : container colours a sample type uses (read only list)
--   dbo.SampleTypeMaster           : Sample Type tab (name unique, one container colour)
--   dbo.LabOptionMaster            : Test Method / Sample Rejection / Sample Remarks tabs
--                                    (optionType 'testMethod' | 'sampleRejection' | 'sampleRemark';
--                                     name unique per type)
--   dbo.InvestigationMaster        : investigations the comments belong to (read only list)
--   dbo.InvestigationCommentMaster : Investigation Comment tab (commentName unique per investigation)
-- Every table has createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId and ipAddress; the
-- audit triggers (migration 999) are added at the end. Seeded with the frontend's dummy rows.
-- Safe to run more than once.

IF OBJECT_ID('dbo.SampleContainerColorMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SampleContainerColorMaster
    (
        colorId        INT              NOT NULL CONSTRAINT PK_SampleContainerColorMaster PRIMARY KEY,
        colorName      VARCHAR(50)      NOT NULL,
        colorCode      VARCHAR(20)      NOT NULL,   -- CSS colour, e.g. '#dc2626'
        isActive       BIT              NOT NULL CONSTRAINT DF_SampleContainerColorMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_SampleContainerColorMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_SampleContainerColorMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_SampleContainerColorMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_SampleContainerColorMaster_name UNIQUE (colorName)
    );
END
GO

MERGE dbo.SampleContainerColorMaster AS t
USING (VALUES
    (1, 'Red', '#dc2626'), (2, 'Lavender', '#a78bfa'), (3, 'Light Blue', '#7dd3fc'),
    (4, 'Grey', '#9ca3af'), (5, 'Yellow', '#facc15'), (6, 'Green', '#16a34a'),
    (7, 'Black', '#111827'), (8, 'White', '#ffffff')
) AS s (colorId, colorName, colorCode)
ON t.colorId = s.colorId
WHEN NOT MATCHED THEN
    INSERT (colorId, colorName, colorCode, createdBy) VALUES (s.colorId, s.colorName, s.colorCode, 'system');
GO

IF OBJECT_ID('dbo.SampleTypeMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SampleTypeMaster
    (
        sampleTypeId     INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SampleTypeMaster PRIMARY KEY,
        sampleTypeName   VARCHAR(100)     NOT NULL,
        containerColorId INT              NOT NULL
            CONSTRAINT FK_SampleTypeMaster_color REFERENCES dbo.SampleContainerColorMaster (colorId),
        isActive         BIT              NOT NULL CONSTRAINT DF_SampleTypeMaster_isActive DEFAULT (1),
        createdBy        VARCHAR(50)      NULL,
        createdOn        DATETIME2(0)     NOT NULL CONSTRAINT DF_SampleTypeMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy   VARCHAR(50)      NULL,
        lastModifiedOn   DATETIME2(0)     NULL,
        ipAddress        VARCHAR(45)      NULL,
        uniqueId         UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_SampleTypeMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_SampleTypeMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_SampleTypeMaster_name UNIQUE (sampleTypeName)
    );
END
GO

MERGE dbo.SampleTypeMaster AS t
USING (VALUES
    ('Serum', 1, 1), ('EDTA Whole Blood', 2, 1), ('Citrate Plasma', 3, 1),
    ('Fluoride Plasma', 4, 1), ('Urine', 8, 0)
) AS s (sampleTypeName, containerColorId, isActive)
ON t.sampleTypeName = s.sampleTypeName
WHEN NOT MATCHED THEN
    INSERT (sampleTypeName, containerColorId, isActive, createdBy)
    VALUES (s.sampleTypeName, s.containerColorId, s.isActive, 'system');
GO

IF OBJECT_ID('dbo.LabOptionMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LabOptionMaster
    (
        optionId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_LabOptionMaster PRIMARY KEY,
        optionType     VARCHAR(20)      NOT NULL
            CONSTRAINT CK_LabOptionMaster_optionType CHECK (optionType IN ('testMethod', 'sampleRejection', 'sampleRemark')),
        optionName     VARCHAR(200)     NOT NULL,
        isActive       BIT              NOT NULL CONSTRAINT DF_LabOptionMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_LabOptionMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LabOptionMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_LabOptionMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_LabOptionMaster_type_name UNIQUE (optionType, optionName)
    );
END
GO

MERGE dbo.LabOptionMaster AS t
USING (VALUES
    ('testMethod', 'ELISA', 1), ('testMethod', 'Chemiluminescence (CLIA)', 1),
    ('testMethod', 'Spectrophotometry', 1), ('testMethod', 'Flow Cytometry', 0),
    ('sampleRejection', 'Haemolysed sample', 1), ('sampleRejection', 'Insufficient quantity', 1),
    ('sampleRejection', 'Clotted sample', 1), ('sampleRejection', 'Wrong container', 1),
    ('sampleRemark', 'Sample received late', 1), ('sampleRemark', 'Patient on medication', 1),
    ('sampleRemark', 'Fasting not confirmed', 0)
) AS s (optionType, optionName, isActive)
ON t.optionType = s.optionType AND t.optionName = s.optionName
WHEN NOT MATCHED THEN
    INSERT (optionType, optionName, isActive, createdBy) VALUES (s.optionType, s.optionName, s.isActive, 'system');
GO

IF OBJECT_ID('dbo.InvestigationMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvestigationMaster
    (
        investigationId   INT              NOT NULL CONSTRAINT PK_InvestigationMaster PRIMARY KEY,
        investigationCode VARCHAR(20)      NOT NULL,
        investigationName VARCHAR(150)     NOT NULL,
        isActive          BIT              NOT NULL CONSTRAINT DF_InvestigationMaster_isActive DEFAULT (1),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL CONSTRAINT DF_InvestigationMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy    VARCHAR(50)      NULL,
        lastModifiedOn    DATETIME2(0)     NULL,
        ipAddress         VARCHAR(45)      NULL,
        uniqueId          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_InvestigationMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_InvestigationMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_InvestigationMaster_code UNIQUE (investigationCode)
    );
END
GO

MERGE dbo.InvestigationMaster AS t
USING (VALUES
    (1, 'LIP', 'Lipid Profile'), (2, 'LFT', 'Liver Function Test (LFT)'),
    (3, 'CBC', 'Complete Blood Count (CBC)'), (4, 'KFT', 'Kidney Function Test (KFT)'),
    (5, 'IRN', 'Iron Studies')
) AS s (investigationId, investigationCode, investigationName)
ON t.investigationId = s.investigationId
WHEN NOT MATCHED THEN
    INSERT (investigationId, investigationCode, investigationName, createdBy)
    VALUES (s.investigationId, s.investigationCode, s.investigationName, 'system');
GO

IF OBJECT_ID('dbo.InvestigationCommentMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvestigationCommentMaster
    (
        commentId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_InvestigationCommentMaster PRIMARY KEY,
        investigationId INT              NOT NULL
            CONSTRAINT FK_InvestigationCommentMaster_investigation REFERENCES dbo.InvestigationMaster (investigationId),
        commentName     VARCHAR(100)     NOT NULL,
        commentValue    VARCHAR(500)     NOT NULL,
        isActive        BIT              NOT NULL CONSTRAINT DF_InvestigationCommentMaster_isActive DEFAULT (1),
        createdBy       VARCHAR(50)      NULL,
        createdOn       DATETIME2(0)     NOT NULL CONSTRAINT DF_InvestigationCommentMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy  VARCHAR(50)      NULL,
        lastModifiedOn  DATETIME2(0)     NULL,
        ipAddress       VARCHAR(45)      NULL,
        uniqueId        UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_InvestigationCommentMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_InvestigationCommentMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_InvestigationCommentMaster_investigation_name UNIQUE (investigationId, commentName)
    );
END
GO

MERGE dbo.InvestigationCommentMaster AS t
USING (VALUES (1, 'Fasting', 'Twelve hour fasting sample recommended')) AS s (investigationId, commentName, commentValue)
ON t.investigationId = s.investigationId AND t.commentName = s.commentName
WHEN NOT MATCHED THEN
    INSERT (investigationId, commentName, commentValue, createdBy)
    VALUES (s.investigationId, s.commentName, s.commentValue, 'system');
GO
