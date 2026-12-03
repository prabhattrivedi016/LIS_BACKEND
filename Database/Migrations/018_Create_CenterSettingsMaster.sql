-- Creates dbo.CenterSettingsMaster: the billing settings of a center (one row per center,
-- saved by dbo.usp_CreateUpdateCenterSettingsMaster, read by dbo.usp_GetCenterSettingsMaster).
-- rateTypeId        = dbo.PanelMaster.panelId; rateType = that panel's name (copied by the SP)
-- salesExecutiveId  = dbo.SalesMaster.salesId; salesName = that person's name (copied)
-- settlementTypeId  = dbo.PickListMaster id of the 'settlementType' list (added below)
-- uhid/bill/receiptSequenceId = dbo.SequenceMaster.sequenceId; *Sequence = its preview (copied)
-- dealDocument      = the uploaded file as a base64 data URL ("data:<type>;base64,...")
-- createdBy / modifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.CenterSettingsMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CenterSettingsMaster
    (
        centerSettingId     INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_CenterSettingsMaster PRIMARY KEY,
        centerId            INT              NOT NULL,
        rateTypeId          INT              NOT NULL,
        rateType            VARCHAR(100)     NULL,
        ownerName           VARCHAR(100)     NOT NULL,
        panNo               VARCHAR(10)      NULL,
        isPanVerified       BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isPanVerified DEFAULT (0),
        salesExecutiveId    INT              NULL,
        salesName           VARCHAR(100)     NULL,
        settlementTypeId    INT              NOT NULL,
        securityAmt         DECIMAL(18, 2)   NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_securityAmt DEFAULT (0),
        creditLimit         DECIMAL(18, 2)   NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_creditLimit DEFAULT (0),
        lowBalanceAlert     DECIMAL(18, 2)   NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_lowBalanceAlert DEFAULT (0),
        dealDocument        VARCHAR(MAX)     NULL,
        dealDocumentName    VARCHAR(255)     NULL,
        uhidSequenceId      INT              NOT NULL,
        uhidSequence        VARCHAR(50)      NULL,
        billSequenceId      INT              NOT NULL,
        billSequence        VARCHAR(50)      NULL,
        receiptSequenceId   INT              NOT NULL,
        receiptSequence     VARCHAR(50)      NULL,
        isPrePrintedBarcode BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isPrePrintedBarcode DEFAULT (0),
        isDueReport         BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isDueReport DEFAULT (0),
        isReportLock        BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isReportLock DEFAULT (0),
        isBookingLock       BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isBookingLock DEFAULT (0),
        isSmsAllow          BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isSmsAllow DEFAULT (0),
        isEmailAllow        BIT              NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_isEmailAllow DEFAULT (0),
        createdBy           VARCHAR(50)      NULL,
        createdOn           DATETIME2(0)     NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy          VARCHAR(50)      NULL,
        modifiedOn          DATETIME2(0)     NULL,
        uniqueId            UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_CenterSettingsMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_CenterSettingsMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_CenterSettingsMaster_centerId UNIQUE (centerId)
    );
END
GO

-- Settlement Type dropdown values (getPickListMaster?fieldName=settlementType)
IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster WHERE name = 'settlementType' AND value = 'Direct Settlement')
    INSERT INTO dbo.PickListMaster (name, value) VALUES ('settlementType', 'Direct Settlement');
IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster WHERE name = 'settlementType' AND value = 'Monthly Settlement')
    INSERT INTO dbo.PickListMaster (name, value) VALUES ('settlementType', 'Monthly Settlement');
GO
