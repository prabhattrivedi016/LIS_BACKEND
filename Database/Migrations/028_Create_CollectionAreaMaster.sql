-- dbo.CollectionSlotMaster: home-collection time slots of a center (e.g. 07:00-08:00);
--   a start-end pair is unique within the center.
-- dbo.CollectionAreaMaster: the areas a center collects from (Collection Area & Slot):
--   pincode + areaName are unique within the center; slotId = one of the center's slots (optional);
--   homeVisitCharge in rupees.
--   createdBy / modifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.CollectionSlotMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CollectionSlotMaster
    (
        slotId     INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_CollectionSlotMaster PRIMARY KEY,
        centerId   INT              NOT NULL,
        startTime  TIME(0)          NOT NULL,
        endTime    TIME(0)          NOT NULL,
        isActive   BIT              NOT NULL
            CONSTRAINT DF_CollectionSlotMaster_isActive DEFAULT (1),
        createdBy  VARCHAR(50)      NULL,
        createdOn  DATETIME2(0)     NOT NULL
            CONSTRAINT DF_CollectionSlotMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy VARCHAR(50)      NULL,
        modifiedOn DATETIME2(0)     NULL,
        uniqueId   UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_CollectionSlotMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_CollectionSlotMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_CollectionSlotMaster_center_times UNIQUE (centerId, startTime, endTime)
    );
END
GO

IF OBJECT_ID('dbo.CollectionAreaMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CollectionAreaMaster
    (
        areaId             INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_CollectionAreaMaster PRIMARY KEY,
        centerId           INT              NOT NULL,
        pincode            CHAR(6)          NOT NULL,
        areaName           VARCHAR(100)     NOT NULL,
        slotId             INT              NULL
            CONSTRAINT FK_CollectionAreaMaster_slot REFERENCES dbo.CollectionSlotMaster (slotId),
        maxBookingsPerSlot INT              NULL,
        homeVisitCharge    DECIMAL(10, 2)   NULL,
        isActive           BIT              NOT NULL
            CONSTRAINT DF_CollectionAreaMaster_isActive DEFAULT (1),
        createdBy          VARCHAR(50)      NULL,
        createdOn          DATETIME2(0)     NOT NULL
            CONSTRAINT DF_CollectionAreaMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy         VARCHAR(50)      NULL,
        modifiedOn         DATETIME2(0)     NULL,
        uniqueId           UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_CollectionAreaMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_CollectionAreaMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_CollectionAreaMaster_center_pincode_name UNIQUE (centerId, pincode, areaName)
    );
END
GO
