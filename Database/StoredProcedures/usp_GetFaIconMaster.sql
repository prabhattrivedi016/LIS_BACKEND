CREATE OR ALTER PROCEDURE dbo.usp_GetFaIconMaster
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT faIconId, faIconName, faIconClass, isActive, uniqueId
    FROM dbo.FaIconMaster
    WHERE (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY faIconId
    OPTION (RECOMPILE);
END
