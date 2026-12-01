-- Rate lists belong to a center: adds dbo.RateListMaster.centerId (dbo.CenterMaster.centerId)
-- and makes rateListName unique per center instead of across all centers.
-- centerId stays NULL-able for rows created before this change; the API requires it.
-- Safe to run more than once.

IF COL_LENGTH('dbo.RateListMaster', 'centerId') IS NULL
BEGIN
    ALTER TABLE dbo.RateListMaster ADD centerId INT NULL;
END
GO

IF EXISTS (SELECT 1 FROM sys.key_constraints
           WHERE name = 'UQ_RateListMaster_rateListName'
             AND parent_object_id = OBJECT_ID('dbo.RateListMaster'))
BEGIN
    ALTER TABLE dbo.RateListMaster DROP CONSTRAINT UQ_RateListMaster_rateListName;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints
               WHERE name = 'UQ_RateListMaster_centerId_rateListName'
                 AND parent_object_id = OBJECT_ID('dbo.RateListMaster'))
BEGIN
    ALTER TABLE dbo.RateListMaster
        ADD CONSTRAINT UQ_RateListMaster_centerId_rateListName UNIQUE (centerId, rateListName);
END
GO

-- the status-change API was removed; isActive is set by usp_CreateUpdateRateListMaster
DROP PROCEDURE IF EXISTS dbo.usp_UpdateRateListStatus;
GO
