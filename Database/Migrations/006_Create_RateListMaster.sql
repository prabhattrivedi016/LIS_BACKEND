-- Creates dbo.RateListMaster: the rate lists (price lists) used by panels and the rate manager.
-- createdBy / modifiedBy = UserId (dbo.UserMaster) of the user who created / last changed the row.
-- rateListName is unique. Safe to run more than once.

IF OBJECT_ID('dbo.RateListMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RateListMaster
    (
        rateListId   INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_RateListMaster PRIMARY KEY,
        rateListName VARCHAR(100) NOT NULL,
        isActive     BIT          NOT NULL
            CONSTRAINT DF_RateListMaster_isActive DEFAULT (1),
        createdBy    INT          NULL,
        createdOn    DATETIME2(0) NOT NULL
            CONSTRAINT DF_RateListMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy   INT          NULL,
        modifiedOn   DATETIME2(0) NULL,
        CONSTRAINT UQ_RateListMaster_rateListName UNIQUE (rateListName)
    );
END
GO
