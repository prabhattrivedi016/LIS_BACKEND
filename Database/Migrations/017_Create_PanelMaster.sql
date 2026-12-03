-- Creates dbo.PanelMaster: the panels (cash, insurance, corporate, ...) of a center.
-- rateListId    = dbo.RateListMaster.rateListId the panel follows (OPD);
-- rateListName  = that rate list's name, copied by the SP on every save.
-- allowedPaymentModes = dbo.PaymentModeMaster ids, comma separated, e.g. '1,2,3'.
-- activeInCenters     = dbo.CenterMaster ids the panel is active in, e.g. '1,2'.
-- createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- panelName and panelCode are each unique per center. Safe to run more than once.

IF OBJECT_ID('dbo.PanelMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PanelMaster
    (
        panelId             INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_PanelMaster PRIMARY KEY,
        centerId            INT              NOT NULL,
        panelName           VARCHAR(100)     NOT NULL,
        panelCode           VARCHAR(20)      NOT NULL,
        rateListId          INT              NOT NULL,
        rateListName        VARCHAR(100)     NULL,
        allowedPaymentModes VARCHAR(500)     NULL,
        activeInCenters     VARCHAR(1000)    NULL,
        isActive            BIT              NOT NULL
            CONSTRAINT DF_PanelMaster_isActive DEFAULT (1),
        createdBy           VARCHAR(50)      NULL,
        createdOn           DATETIME2(0)     NOT NULL
            CONSTRAINT DF_PanelMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy      VARCHAR(50)      NULL,
        lastModifiedOn      DATETIME2(0)     NULL,
        uniqueId            UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_PanelMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_PanelMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_PanelMaster_centerId_panelName UNIQUE (centerId, panelName),
        CONSTRAINT UQ_PanelMaster_centerId_panelCode UNIQUE (centerId, panelCode)
    );
END
GO
