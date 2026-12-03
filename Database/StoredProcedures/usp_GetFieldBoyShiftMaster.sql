CREATE OR ALTER PROCEDURE dbo.usp_GetFieldBoyShiftMaster
    @ShiftId  INT = NULL,
    @IsActive BIT = NULL  -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- times as "HH:mm"
    SELECT shiftId,
           CONVERT(VARCHAR(5), startTime, 108) AS startTime,
           CONVERT(VARCHAR(5), endTime, 108)   AS endTime,
           CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.FieldBoyShiftMaster
    WHERE (@ShiftId IS NULL OR shiftId = @ShiftId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY startTime, endTime
    OPTION (RECOMPILE);
END
