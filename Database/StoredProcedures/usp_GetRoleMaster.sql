CREATE OR ALTER PROCEDURE dbo.usp_GetRoleMaster
    @RoleId   INT = NULL,
    @CenterId INT = NULL,   -- roles created in this center OR active in it (mappingCenters)
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- mappingCenters is comma separated center ids, e.g. '1,4'
    SELECT
        roleId, centerId, roleName, mappingCenters, isActive,
        faIconId, faIconName, faIconClass,
        createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.RoleMaster r
    WHERE (@RoleId IS NULL OR r.roleId = @RoleId)
      AND (@CenterId IS NULL
           OR r.centerId = @CenterId
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(r.mappingCenters, ''), ',') c
                      WHERE TRY_CAST(c.value AS INT) = @CenterId))
      AND (@IsActive IS NULL OR r.isActive = @IsActive)
    ORDER BY r.roleName
    OPTION (RECOMPILE);
END
