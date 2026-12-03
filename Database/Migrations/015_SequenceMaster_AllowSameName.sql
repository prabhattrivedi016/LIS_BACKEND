-- name is now the sequence type (UHID / Bill / Receipt): a center can have several
-- sequences of each type, so the name no longer has to be unique per center.
-- Safe to run more than once.

IF EXISTS (SELECT 1 FROM sys.objects WHERE name = 'UQ_SequenceMaster_centerId_name')
    ALTER TABLE dbo.SequenceMaster DROP CONSTRAINT UQ_SequenceMaster_centerId_name;
GO
