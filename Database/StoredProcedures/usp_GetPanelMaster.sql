CREATE OR ALTER PROCEDURE dbo.usp_GetPanelMaster
    @PanelId  INT = NULL,
    @CenterId INT = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- allowedPaymentModes / activeInCenters are comma separated ids, e.g. '1,2,3'
    SELECT
        panelId, centerId, panelName, panelCode, rateListId, rateListName,
        allowedPaymentModes, activeInCenters, isActive,
        createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.PanelMaster
    WHERE (@PanelId IS NULL OR panelId = @PanelId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY panelName
    OPTION (RECOMPILE);
END
