CREATE OR ALTER PROCEDURE dbo.usp_GetSampleContainerColorMaster
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Lab Master > Sample Type "Sample Container Color" dropdown
    SELECT colorId, colorName, colorCode, CAST(isActive AS INT) AS isActive
    FROM dbo.SampleContainerColorMaster
    WHERE (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY colorId;
END
