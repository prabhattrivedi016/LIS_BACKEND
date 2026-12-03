CREATE OR ALTER PROCEDURE dbo.usp_GetCollectionAreaMaster
    @AreaId   INT = NULL,
    @CenterId INT = NULL,  -- that center's areas
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- slotStart / slotEnd = "HH:mm" of the slot (NULL = none)
    SELECT a.areaId, a.centerId, a.pincode, a.areaName, a.slotId,
           CONVERT(VARCHAR(5), s.startTime, 108) AS slotStart,
           CONVERT(VARCHAR(5), s.endTime, 108)   AS slotEnd,
           a.maxBookingsPerSlot, a.homeVisitCharge,
           CAST(a.isActive AS INT) AS isActive,
           a.createdBy, a.createdOn, a.modifiedBy, a.modifiedOn, a.uniqueId
    FROM dbo.CollectionAreaMaster a
    LEFT JOIN dbo.CollectionSlotMaster s ON s.slotId = a.slotId
    WHERE (@AreaId IS NULL OR a.areaId = @AreaId)
      AND (@CenterId IS NULL OR a.centerId = @CenterId)
      AND (@IsActive IS NULL OR a.isActive = @IsActive)
    ORDER BY a.pincode, a.areaName
    OPTION (RECOMPILE);
END
