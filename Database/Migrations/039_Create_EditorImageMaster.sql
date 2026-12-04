-- dbo.EditorImageMaster: images uploaded from the rich-text (CKEditor) fields, e.g. Print Settings >
-- Header-Footer. The file is stored under wwwroot/uploads/editor/yyyy/MM/<guid>.<ext> and the editor's
-- HTML keeps its URL (/uploads/editor/...). One row per uploaded file.
-- Audit columns as every table; the trigger (migration 999) writes ipAddress / createdBy.
-- Safe to run more than once.

IF OBJECT_ID('dbo.EditorImageMaster', 'U') IS NULL
CREATE TABLE dbo.EditorImageMaster
(
    imageId        INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_EditorImageMaster PRIMARY KEY,
    originalName   NVARCHAR(255)    NOT NULL,   -- the file name the user picked
    filePath       VARCHAR(300)     NOT NULL,   -- relative to wwwroot, e.g. uploads/editor/2026/12/<guid>.png
    contentType    VARCHAR(50)      NOT NULL,
    fileSize       INT              NOT NULL,   -- bytes
    createdBy      VARCHAR(50)      NULL,
    createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_EditorImageMaster_createdOn DEFAULT (SYSDATETIME()),
    lastModifiedBy VARCHAR(50)      NULL,
    lastModifiedOn DATETIME2(0)     NULL,
    ipAddress      VARCHAR(45)      NULL,
    uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_EditorImageMaster_uniqueId DEFAULT (NEWID()),
    CONSTRAINT UQ_EditorImageMaster_uniqueId UNIQUE (uniqueId),
    CONSTRAINT UQ_EditorImageMaster_filePath UNIQUE (filePath)
);
GO
