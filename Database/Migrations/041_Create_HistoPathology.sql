-- Histo Pathology masters (Lab controller), shared by every center:
--   dbo.HistoOptionMaster               : dropdown values added with the "+" buttons
--                                         (optionType 'fixative' | 'stainType'; name unique per type)
--   dbo.StainMaster                     : Stain / IHC Marker page (name unique, code unique when given)
--   dbo.HistoReportTemplateMaster       : Histo Report Template page (name unique; specimenSiteId NULL = any site;
--                                         gross / microscopy / diagnosis are HTML from the rich-text editor)
--   dbo.HistoReportTemplateStainMapping : the stains / IHC markers a template orders by default (in order)
--   dbo.SpecimenSiteMaster              : Specimen Site (Topography) page (name unique, code / SNOMED CT unique
--                                         when given; default template = one of the site's templates or an "any site" one)
-- Every table has createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId and ipAddress; the audit
-- triggers (migration 999) are added at the end. Seed rows: migration 042. Safe to run more than once.

IF OBJECT_ID('dbo.HistoOptionMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistoOptionMaster
    (
        optionId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_HistoOptionMaster PRIMARY KEY,
        optionType     VARCHAR(20)      NOT NULL
            CONSTRAINT CK_HistoOptionMaster_optionType CHECK (optionType IN ('fixative', 'stainType')),
        optionName     NVARCHAR(100)    NOT NULL,
        isActive       BIT              NOT NULL CONSTRAINT DF_HistoOptionMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_HistoOptionMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_HistoOptionMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_HistoOptionMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_HistoOptionMaster_type_name UNIQUE (optionType, optionName)
    );
END
GO

IF OBJECT_ID('dbo.StainMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StainMaster
    (
        stainId        INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_StainMaster PRIMARY KEY,
        stainName      NVARCHAR(100)    NOT NULL,
        stainCode      VARCHAR(10)      NULL,       -- uppercase A-Z 0-9; NULL = none (unique when given, checked by the SP)
        stainTypeId    INT              NULL
            CONSTRAINT FK_StainMaster_stainType REFERENCES dbo.HistoOptionMaster (optionId),
        charge         DECIMAL(10, 2)   NOT NULL CONSTRAINT DF_StainMaster_charge DEFAULT (0),  -- rupees, 0 = no separate charge
        isActive       BIT              NOT NULL CONSTRAINT DF_StainMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_StainMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_StainMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_StainMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_StainMaster_name UNIQUE (stainName),
        CONSTRAINT CK_StainMaster_charge CHECK (charge >= 0)
    );
END
GO

IF OBJECT_ID('dbo.SpecimenSiteMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SpecimenSiteMaster
    (
        specimenSiteId    INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SpecimenSiteMaster PRIMARY KEY,
        siteName          NVARCHAR(100)    NOT NULL,
        siteCode          VARCHAR(10)      NULL,    -- uppercase A-Z 0-9; NULL = none
        snomedCode        VARCHAR(18)      NULL,    -- SNOMED CT body structure concept id (6-18 digits); NULL = none
        fixativeId        INT              NULL
            CONSTRAINT FK_SpecimenSiteMaster_fixative REFERENCES dbo.HistoOptionMaster (optionId),
        defaultTemplateId INT              NULL,    -- FK added below (the template table refers back to this one)
        isActive          BIT              NOT NULL CONSTRAINT DF_SpecimenSiteMaster_isActive DEFAULT (1),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL CONSTRAINT DF_SpecimenSiteMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy    VARCHAR(50)      NULL,
        lastModifiedOn    DATETIME2(0)     NULL,
        ipAddress         VARCHAR(45)      NULL,
        uniqueId          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_SpecimenSiteMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_SpecimenSiteMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_SpecimenSiteMaster_name UNIQUE (siteName)
    );
END
GO

IF OBJECT_ID('dbo.HistoReportTemplateMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistoReportTemplateMaster
    (
        templateId           INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_HistoReportTemplateMaster PRIMARY KEY,
        templateName         NVARCHAR(100)    NOT NULL,
        specimenSiteId       INT              NULL  -- NULL = usable for any specimen site
            CONSTRAINT FK_HistoReportTemplateMaster_site REFERENCES dbo.SpecimenSiteMaster (specimenSiteId),
        grossTemplate        NVARCHAR(MAX)    NULL, -- HTML
        microscopyTemplate   NVARCHAR(MAX)    NULL, -- HTML
        diagnosisTemplate    NVARCHAR(MAX)    NULL, -- HTML
        hasSynopticChecklist BIT              NOT NULL CONSTRAINT DF_HistoReportTemplateMaster_synoptic DEFAULT (0),
        isActive             BIT              NOT NULL CONSTRAINT DF_HistoReportTemplateMaster_isActive DEFAULT (1),
        createdBy            VARCHAR(50)      NULL,
        createdOn            DATETIME2(0)     NOT NULL CONSTRAINT DF_HistoReportTemplateMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy       VARCHAR(50)      NULL,
        lastModifiedOn       DATETIME2(0)     NULL,
        ipAddress            VARCHAR(45)      NULL,
        uniqueId             UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_HistoReportTemplateMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_HistoReportTemplateMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_HistoReportTemplateMaster_name UNIQUE (templateName)
    );
END
GO

IF OBJECT_ID('dbo.FK_SpecimenSiteMaster_defaultTemplate', 'F') IS NULL
    ALTER TABLE dbo.SpecimenSiteMaster ADD CONSTRAINT FK_SpecimenSiteMaster_defaultTemplate
        FOREIGN KEY (defaultTemplateId) REFERENCES dbo.HistoReportTemplateMaster (templateId);
GO

IF OBJECT_ID('dbo.HistoReportTemplateStainMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistoReportTemplateStainMapping
    (
        templateId     INT              NOT NULL
            CONSTRAINT FK_HistoReportTemplateStainMapping_template REFERENCES dbo.HistoReportTemplateMaster (templateId),
        stainId        INT              NOT NULL
            CONSTRAINT FK_HistoReportTemplateStainMapping_stain REFERENCES dbo.StainMaster (stainId),
        sequenceNo     INT              NOT NULL,   -- order the stains were picked in
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_HistoReportTemplateStainMapping_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_HistoReportTemplateStainMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT PK_HistoReportTemplateStainMapping PRIMARY KEY (templateId, stainId),
        CONSTRAINT UQ_HistoReportTemplateStainMapping_uniqueId UNIQUE (uniqueId)
    );
END
GO
