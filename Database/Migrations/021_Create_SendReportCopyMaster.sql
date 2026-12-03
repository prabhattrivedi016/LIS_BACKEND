-- dbo.SendReportCopyMaster: the "Send Report Copy Via" options of Doctor Master (WhatsApp, Email, ...).
--   reportName is unique. createdBy / lastModifiedBy = userName of the logged-in user (access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.SendReportCopyMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SendReportCopyMaster
    (
        sendReportId   INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_SendReportCopyMaster PRIMARY KEY,
        reportName     VARCHAR(100)     NOT NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_SendReportCopyMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_SendReportCopyMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_SendReportCopyMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_SendReportCopyMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_SendReportCopyMaster_reportName UNIQUE (reportName)
    );
END
GO
