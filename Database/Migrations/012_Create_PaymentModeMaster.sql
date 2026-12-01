-- Creates dbo.PaymentModeMaster: the payment modes (Cash, Card, UPI, ...) of a center.
-- paymentModeTypeId = dbo.PickListMaster.id where name = 'payModeType' (Cash, Credit, Cheque, ...).
-- createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- paymentModeName is unique per center. Safe to run more than once.

IF OBJECT_ID('dbo.PaymentModeMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PaymentModeMaster
    (
        paymentModeId     INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_PaymentModeMaster PRIMARY KEY,
        centerId          INT              NOT NULL,
        paymentModeName   VARCHAR(100)     NOT NULL,
        paymentModeTypeId INT              NOT NULL,
        isRefundAllowed   BIT              NOT NULL
            CONSTRAINT DF_PaymentModeMaster_isRefundAllowed DEFAULT (0),
        isActive          BIT              NOT NULL
            CONSTRAINT DF_PaymentModeMaster_isActive DEFAULT (1),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL
            CONSTRAINT DF_PaymentModeMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy    VARCHAR(50)      NULL,
        lastModifiedOn    DATETIME2(0)     NULL,
        uniqueId          UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_PaymentModeMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_PaymentModeMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_PaymentModeMaster_centerId_paymentModeName UNIQUE (centerId, paymentModeName)
    );
END
GO
