-- dbo.DiscountApprovalMaster: discount approval levels (Discount Approval Master).
--   discountApprovalName is unique. createdBy / lastModifiedBy = userName of the logged-in user.
-- dbo.DiscountApprovalCenterMapping: the centers each discount approval applies to
--   ("Map in Centers"), one row per center.
-- Safe to run more than once.

IF OBJECT_ID('dbo.DiscountApprovalMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DiscountApprovalMaster
    (
        discountApprovalId   INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DiscountApprovalMaster PRIMARY KEY,
        discountApprovalName VARCHAR(100)     NOT NULL,
        isActive             BIT              NOT NULL
            CONSTRAINT DF_DiscountApprovalMaster_isActive DEFAULT (1),
        createdBy            VARCHAR(50)      NULL,
        createdOn            DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DiscountApprovalMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy       VARCHAR(50)      NULL,
        lastModifiedOn       DATETIME2(0)     NULL,
        uniqueId             UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DiscountApprovalMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DiscountApprovalMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DiscountApprovalMaster_name UNIQUE (discountApprovalName)
    );
END
GO

IF OBJECT_ID('dbo.DiscountApprovalCenterMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DiscountApprovalCenterMapping
    (
        discountApprovalCenterId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_DiscountApprovalCenterMapping PRIMARY KEY,
        discountApprovalId       INT              NOT NULL
            CONSTRAINT FK_DiscountApprovalCenterMapping_approval
                REFERENCES dbo.DiscountApprovalMaster (discountApprovalId),
        centerId                 INT              NOT NULL
            CONSTRAINT FK_DiscountApprovalCenterMapping_center
                REFERENCES dbo.CenterMaster (centerId),
        createdBy                VARCHAR(50)      NULL,
        createdOn                DATETIME2(0)     NOT NULL
            CONSTRAINT DF_DiscountApprovalCenterMapping_createdOn DEFAULT (SYSDATETIME()),
        uniqueId                 UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_DiscountApprovalCenterMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DiscountApprovalCenterMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DiscountApprovalCenterMapping_approval_center UNIQUE (discountApprovalId, centerId)
    );

    CREATE INDEX IX_DiscountApprovalCenterMapping_centerId
        ON dbo.DiscountApprovalCenterMapping (centerId);
END
GO
