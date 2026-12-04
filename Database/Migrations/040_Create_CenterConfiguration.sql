-- Center Configuration (Admin controller): the per-center settings that no other table keeps.
-- (Rate type, owner, PAN, sales executive, settlement type, amounts, number sequences and the six
--  access flags stay in dbo.CenterSettingsMaster, shared with the Center Settings tab.)
--   dbo.CenterConfigurationMaster : one row per center (billing extras, access, notifications, report & print)
--   dbo.CenterWorkingHourMaster   : one row per center + weekday (1 = Monday ... 7 = Sunday)
-- Audit columns as every table (triggers: migration 999). Seeded from the frontend's dummy settings:
-- center 1 gets its values, every center gets the usual working hours. Safe to run more than once.

IF OBJECT_ID('dbo.CenterConfigurationMaster', 'U') IS NULL
CREATE TABLE dbo.CenterConfigurationMaster
(
    configurationId        INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_CenterConfigurationMaster PRIMARY KEY,
    centerId               INT              NOT NULL
        CONSTRAINT FK_CenterConfigurationMaster_center REFERENCES dbo.CenterMaster (centerId),
    gstin                  VARCHAR(15)      NULL,
    maxDiscountPercent     DECIMAL(5, 2)    NOT NULL CONSTRAINT DF_CenterConfigurationMaster_maxDiscount DEFAULT (0),
    isRoundOffBills        BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_roundOff DEFAULT (0),
    isAllowBackDateBooking BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_backDate DEFAULT (0),
    isAllowHomeCollection  BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_homeCollection DEFAULT (0),
    isWhatsappAllow        BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_whatsapp DEFAULT (0),
    isAutoSendReport       BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_autoSend DEFAULT (0),
    isCriticalValueAlert   BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_critical DEFAULT (0),
    alertMobile            VARCHAR(10)      NULL,
    isPrintLetterhead      BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_letterhead DEFAULT (0),
    isPrintNablLogo        BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_nabl DEFAULT (0),
    isPrintDoctorSignature BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_signature DEFAULT (0),
    isPrintQrCode          BIT              NOT NULL CONSTRAINT DF_CenterConfigurationMaster_qr DEFAULT (0),
    reportWatermark        VARCHAR(40)      NULL,
    reportFooterNote       VARCHAR(500)     NULL,
    createdBy              VARCHAR(50)      NULL,
    createdOn              DATETIME2(0)     NOT NULL CONSTRAINT DF_CenterConfigurationMaster_createdOn DEFAULT (SYSDATETIME()),
    lastModifiedBy         VARCHAR(50)      NULL,
    lastModifiedOn         DATETIME2(0)     NULL,
    ipAddress              VARCHAR(45)      NULL,
    uniqueId               UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_CenterConfigurationMaster_uniqueId DEFAULT (NEWID()),
    CONSTRAINT UQ_CenterConfigurationMaster_uniqueId UNIQUE (uniqueId),
    CONSTRAINT UQ_CenterConfigurationMaster_center UNIQUE (centerId)
);
GO

IF OBJECT_ID('dbo.CenterWorkingHourMaster', 'U') IS NULL
CREATE TABLE dbo.CenterWorkingHourMaster
(
    workingHourId  INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_CenterWorkingHourMaster PRIMARY KEY,
    centerId       INT              NOT NULL
        CONSTRAINT FK_CenterWorkingHourMaster_center REFERENCES dbo.CenterMaster (centerId),
    dayOfWeek      TINYINT          NOT NULL
        CONSTRAINT CK_CenterWorkingHourMaster_day CHECK (dayOfWeek BETWEEN 1 AND 7),   -- 1 = Monday
    isOpen         BIT              NOT NULL,
    openTime       TIME(0)          NULL,
    closeTime      TIME(0)          NULL,
    createdBy      VARCHAR(50)      NULL,
    createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_CenterWorkingHourMaster_createdOn DEFAULT (SYSDATETIME()),
    lastModifiedBy VARCHAR(50)      NULL,
    lastModifiedOn DATETIME2(0)     NULL,
    ipAddress      VARCHAR(45)      NULL,
    uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_CenterWorkingHourMaster_uniqueId DEFAULT (NEWID()),
    CONSTRAINT UQ_CenterWorkingHourMaster_uniqueId UNIQUE (uniqueId),
    CONSTRAINT UQ_CenterWorkingHourMaster_center_day UNIQUE (centerId, dayOfWeek)
);
GO

-- center 1: the dummy configuration the screen had
IF NOT EXISTS (SELECT 1 FROM dbo.CenterConfigurationMaster)
   AND EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = 1)
INSERT INTO dbo.CenterConfigurationMaster
    (centerId, gstin, maxDiscountPercent, isRoundOffBills, isAllowBackDateBooking, isAllowHomeCollection,
     isWhatsappAllow, isAutoSendReport, isCriticalValueAlert, alertMobile,
     isPrintLetterhead, isPrintNablLogo, isPrintDoctorSignature, isPrintQrCode,
     reportWatermark, reportFooterNote, createdBy)
VALUES
    (1, '09ABCDE1234F1Z5', 15, 1, 0, 1,
     0, 1, 1, '9876543210',
     1, 1, 1, 1,
     NULL, 'Results relate only to the sample tested.', 'system');
GO

-- every center: Monday-Friday 08:00-20:00, Saturday 08:00-14:00, Sunday closed
IF NOT EXISTS (SELECT 1 FROM dbo.CenterWorkingHourMaster)
INSERT INTO dbo.CenterWorkingHourMaster (centerId, dayOfWeek, isOpen, openTime, closeTime, createdBy)
SELECT c.centerId, d.dayOfWeek, d.isOpen, d.openTime, d.closeTime, 'system'
FROM dbo.CenterMaster c
CROSS JOIN (VALUES
    (1, 1, '08:00', '20:00'), (2, 1, '08:00', '20:00'), (3, 1, '08:00', '20:00'),
    (4, 1, '08:00', '20:00'), (5, 1, '08:00', '20:00'), (6, 1, '08:00', '14:00'),
    (7, 0, '08:00', '20:00')
) AS d (dayOfWeek, isOpen, openTime, closeTime);
GO
