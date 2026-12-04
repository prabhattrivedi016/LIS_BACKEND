CREATE OR ALTER PROCEDURE dbo.usp_SearchRoleMaster
    @FromDate DATE        = NULL,  -- createdOn on or after this date
    @ToDate   DATE        = NULL,  -- createdOn on or before this date (whole day included)
    @RoleName VARCHAR(50) = NULL,  -- partial match
    @CenterId INT         = NULL,  -- roles created in this center OR active in it (mappingCenters)
    @IsActive BIT         = NULL   -- exact
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. The API escapes LIKE wildcards (%, _, [).
    -- Same columns as dbo.usp_GetRoleMaster.
    SELECT
        roleId, centerId, roleName, mappingCenters, isActive,
        faIconId, faIconName, faIconClass,
        createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.RoleMaster r
    WHERE (@FromDate IS NULL OR r.createdOn >= @FromDate)
      AND (@ToDate   IS NULL OR r.createdOn <  DATEADD(DAY, 1, @ToDate))
      AND (@RoleName IS NULL OR r.roleName LIKE '%' + @RoleName + '%')
      AND (@CenterId IS NULL
           OR r.centerId = @CenterId
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(r.mappingCenters, ''), ',') c
                      WHERE TRY_CAST(c.value AS INT) = @CenterId))
      AND (@IsActive IS NULL OR r.isActive = @IsActive)
    ORDER BY r.roleName
    OPTION (RECOMPILE);
END
