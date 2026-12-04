CREATE OR ALTER PROCEDURE dbo.usp_GetSampleTypeMaster
    @SampleTypeId INT = NULL,  -- one sample type
    @IsActive     BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.sampleTypeId, s.sampleTypeName, s.containerColorId, c.colorName, c.colorCode,
           CAST(s.isActive AS INT) AS isActive,
           s.createdBy, s.createdOn, s.lastModifiedBy, s.lastModifiedOn, s.ipAddress, s.uniqueId
    FROM dbo.SampleTypeMaster s
    LEFT JOIN dbo.SampleContainerColorMaster c ON c.colorId = s.containerColorId
    WHERE (@SampleTypeId IS NULL OR s.sampleTypeId = @SampleTypeId)
      AND (@IsActive IS NULL OR s.isActive = @IsActive)
    ORDER BY s.sampleTypeName
    OPTION (RECOMPILE);
END
