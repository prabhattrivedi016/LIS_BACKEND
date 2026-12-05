CREATE OR ALTER PROCEDURE dbo.usp_GetHistoOptionMaster
    @OptionId   INT         = NULL,  -- one option
    @OptionType VARCHAR(20) = NULL,  -- 'fixative' | 'stainType'
    @IsActive   BIT         = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Histo Pathology dropdowns: Specimen Site > Fixative, Stain / IHC Marker > Type
    SELECT optionId, optionType, optionName, CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.HistoOptionMaster
    WHERE (@OptionId IS NULL OR optionId = @OptionId)
      AND (@OptionType IS NULL OR optionType = @OptionType)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY optionName
    OPTION (RECOMPILE);
END
