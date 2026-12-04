CREATE OR ALTER PROCEDURE dbo.usp_GetLabOptionMaster
    @OptionId   INT         = NULL,  -- one option
    @OptionType VARCHAR(20) = NULL,  -- 'testMethod' | 'sampleRejection' | 'sampleRemark'
    @IsActive   BIT         = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Lab Master > Test Method / Sample Rejection / Sample Remarks
    SELECT optionId, optionType, optionName, CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.LabOptionMaster
    WHERE (@OptionId IS NULL OR optionId = @OptionId)
      AND (@OptionType IS NULL OR optionType = @OptionType)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY optionName
    OPTION (RECOMPILE);
END
