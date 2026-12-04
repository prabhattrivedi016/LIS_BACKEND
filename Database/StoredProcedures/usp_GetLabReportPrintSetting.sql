CREATE OR ALTER PROCEDURE dbo.usp_GetLabReportPrintSetting
    @CenterId INT
AS
BEGIN
    SET NOCOUNT ON;
    -- the center's saved overrides (no row = every setting on its default)
    SELECT settingId, centerId, settingsJson, createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.LabReportPrintSettingMaster
    WHERE centerId = @CenterId;
END
