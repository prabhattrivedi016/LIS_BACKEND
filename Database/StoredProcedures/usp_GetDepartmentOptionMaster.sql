CREATE OR ALTER PROCEDURE dbo.usp_GetDepartmentOptionMaster
    @OptionId   INT         = NULL,
    @OptionType VARCHAR(20) = NULL,  -- 'reportFormat' / 'head' (NULL = both)
    @IsActive   BIT         = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT optionId, optionType, optionName, CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.DepartmentOptionMaster
    WHERE (@OptionId IS NULL OR optionId = @OptionId)
      AND (@OptionType IS NULL OR optionType = @OptionType)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY optionType, optionName
    OPTION (RECOMPILE);
END
