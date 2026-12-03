CREATE OR ALTER PROCEDURE dbo.usp_GetUserRoles
    @UserId   INT,   -- the logged-in user (access token); kept for a later user <-> role mapping
    @CenterId INT    -- the branch the user works in
AS
BEGIN
    SET NOCOUNT ON;

    -- the branch's active roles: created in it or with it in mappingCenters
    SELECT r.roleId, r.roleName, r.faIconId, r.faIconName, r.faIconClass
    FROM dbo.RoleMaster r
    WHERE r.isActive = 1
      AND (r.centerId = @CenterId
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(r.mappingCenters, ''), ',') c
                      WHERE TRY_CAST(c.value AS INT) = @CenterId))
    ORDER BY r.roleName
    OPTION (RECOMPILE);
END
