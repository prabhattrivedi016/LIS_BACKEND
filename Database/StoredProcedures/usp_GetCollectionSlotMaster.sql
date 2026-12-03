CREATE OR ALTER PROCEDURE dbo.usp_GetCollectionSlotMaster
    @SlotId   INT = NULL,
    @CenterId INT = NULL,  -- that center's slots
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- times as "HH:mm"
    SELECT slotId, centerId,
           CONVERT(VARCHAR(5), startTime, 108) AS startTime,
           CONVERT(VARCHAR(5), endTime, 108)   AS endTime,
           CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.CollectionSlotMaster
    WHERE (@SlotId IS NULL OR slotId = @SlotId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY startTime, endTime
    OPTION (RECOMPILE);
END
