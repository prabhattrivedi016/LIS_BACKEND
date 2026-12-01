CREATE OR ALTER PROCEDURE dbo.usp_GetRateListMaster
    @RateListId INT = NULL,
    @CenterId   INT = NULL,
    @IsActive   BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        rateListId, rateListName, centerId, isActive,
        createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.RateListMaster
    WHERE (@RateListId IS NULL OR rateListId = @RateListId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY rateListName
    OPTION (RECOMPILE);
END
