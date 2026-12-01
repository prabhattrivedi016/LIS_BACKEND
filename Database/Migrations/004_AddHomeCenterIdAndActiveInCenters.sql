-- 1. dbo.CenterMaster.homeCenterId: the home center a collection center belongs to
--    (NULL for home centers).
-- 2. dbo.UserMaster.ActiveInCenters: centers the user can log in to, as comma separated
--    center ids, e.g. '1,2,3' = active for centers 1, 2 and 3.
-- Safe to run more than once.

IF COL_LENGTH('dbo.CenterMaster', 'homeCenterId') IS NULL
BEGIN
    ALTER TABLE dbo.CenterMaster ADD homeCenterId INT NULL;
END
GO

IF COL_LENGTH('dbo.UserMaster', 'ActiveInCenters') IS NULL
BEGIN
    ALTER TABLE dbo.UserMaster ADD ActiveInCenters VARCHAR(200) NULL;
END
GO
