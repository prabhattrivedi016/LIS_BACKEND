CREATE OR ALTER PROCEDURE dbo.usp_GetStainMaster
    @StainId  INT = NULL,  -- one stain
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Stain / IHC Marker page; stainTypeName from dbo.HistoOptionMaster (stainType)
    SELECT s.stainId, s.stainName, s.stainCode, s.stainTypeId, o.optionName AS stainTypeName,
           s.charge, CAST(s.isActive AS INT) AS isActive,
           s.createdBy, s.createdOn, s.lastModifiedBy, s.lastModifiedOn, s.uniqueId
    FROM dbo.StainMaster s
    LEFT JOIN dbo.HistoOptionMaster o ON o.optionId = s.stainTypeId
    WHERE (@StainId IS NULL OR s.stainId = @StainId)
      AND (@IsActive IS NULL OR s.isActive = @IsActive)
    ORDER BY s.stainName
    OPTION (RECOMPILE);
END
