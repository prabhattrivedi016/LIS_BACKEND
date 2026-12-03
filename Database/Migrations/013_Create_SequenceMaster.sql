-- Creates dbo.SequenceMaster: the number sequences (UHID, Bill, Receipt, ...) of a center,
-- e.g. JRDC/26-27/00000001.
-- fyFormatId: 0 = none, 1 = financial-year end year (2027), 2 = financial-year session (26-27).
-- fyFormat   = the selected FY value ('' / '2027' / '26-27'), see migration 014.
-- preview    = the sequence's first number as shown when it was saved.
-- createdBy / modifiedBy = userName of the logged-in user (from the access token);
-- ipAddress = client IP of the last save.
-- name is unique per center. Safe to run more than once.

IF OBJECT_ID('dbo.SequenceMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SequenceMaster
    (
        sequenceId      INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_SequenceMaster PRIMARY KEY,
        centerId        INT              NOT NULL,
        name            VARCHAR(50)      NOT NULL,
        prefix          VARCHAR(10)      NOT NULL
            CONSTRAINT DF_SequenceMaster_prefix DEFAULT (''),
        firstSeparator  VARCHAR(1)       NOT NULL
            CONSTRAINT DF_SequenceMaster_firstSeparator DEFAULT (''),
        fyFormatId      TINYINT          NOT NULL
            CONSTRAINT DF_SequenceMaster_fyFormatId DEFAULT (0),
        fyFormat        VARCHAR(10)      NOT NULL
            CONSTRAINT DF_SequenceMaster_fyFormat DEFAULT (''),
        secondSeparator VARCHAR(1)       NOT NULL
            CONSTRAINT DF_SequenceMaster_secondSeparator DEFAULT (''),
        length          TINYINT          NOT NULL,
        preview         VARCHAR(50)      NULL,
        isActive        BIT              NOT NULL
            CONSTRAINT DF_SequenceMaster_isActive DEFAULT (1),
        createdBy       VARCHAR(50)      NULL,
        createdOn       DATETIME2(0)     NOT NULL
            CONSTRAINT DF_SequenceMaster_createdOn DEFAULT (SYSDATETIME()),
        modifiedBy      VARCHAR(50)      NULL,
        modifiedOn      DATETIME2(0)     NULL,
        ipAddress       VARCHAR(45)      NULL,
        uniqueId        UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_SequenceMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_SequenceMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_SequenceMaster_centerId_name UNIQUE (centerId, name),
        CONSTRAINT CK_SequenceMaster_fyFormatId CHECK (fyFormatId IN (0, 1, 2)),
        CONSTRAINT CK_SequenceMaster_length CHECK (length BETWEEN 4 AND 10)
    );
END
GO
