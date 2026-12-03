CREATE OR ALTER PROCEDURE dbo.usp_GetFieldBoyMaster
    @FieldBoyId INT = NULL,
    @CenterId   INT = NULL,  -- that center's field boys
    @IsActive   BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- ipAddress is never returned. shiftStart / shiftEnd = "HH:mm" of the shift (NULL = none).
    SELECT f.fieldBoyId, f.centerId, f.fieldBoyCode, f.fullName, f.mobile, f.email,
           CAST(f.isMobileVerified AS INT) AS isMobileVerified,
           CAST(f.isEmailVerified AS INT)  AS isEmailVerified,
           f.servicePincodes, f.vehicleNumber,
           CAST(f.isVehicleVerified AS INT) AS isVehicleVerified,
           f.idProof, f.maxVisitsPerDay, f.shiftId,
           CONVERT(VARCHAR(5), s.startTime, 108) AS shiftStart,
           CONVERT(VARCHAR(5), s.endTime, 108)   AS shiftEnd,
           CAST(f.isActive AS INT) AS isActive,
           f.createdBy, f.createdOn, f.modifiedBy, f.modifiedOn, f.uniqueId
    FROM dbo.FieldBoyMaster f
    LEFT JOIN dbo.FieldBoyShiftMaster s ON s.shiftId = f.shiftId
    WHERE (@FieldBoyId IS NULL OR f.fieldBoyId = @FieldBoyId)
      AND (@CenterId IS NULL OR f.centerId = @CenterId)
      AND (@IsActive IS NULL OR f.isActive = @IsActive)
    ORDER BY f.fullName
    OPTION (RECOMPILE);
END
