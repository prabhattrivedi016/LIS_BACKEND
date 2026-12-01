CREATE OR ALTER PROCEDURE dbo.usp_GetCenterDetails
    @CenterId     INT = NULL,
    @IsActive     BIT = NULL,
    @IsHomeCenter BIT = NULL   -- 1 = home centers (homeCenterId IS NULL), 0 = collection centers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
       *
    FROM dbo.CenterMaster
    WHERE (@CenterId IS NULL OR CenterId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
      AND (@IsHomeCenter IS NULL
           OR (@IsHomeCenter = 1 AND homeCenterId IS NULL)
           OR (@IsHomeCenter = 0 AND homeCenterId IS NOT NULL))
    ORDER BY CenterId
    OPTION (RECOMPILE);
END
