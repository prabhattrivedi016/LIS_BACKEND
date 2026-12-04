-- The roles a user can work as in a center (header role picker):
-- active roles that work in the center (created in it or listed in mappingCenters) and are granted
-- in User Authorization > Roles, to the user (typeId 1) or to one of the user's groups (typeId 2).
CREATE OR ALTER FUNCTION dbo.fn_UserCenterRoles (@UserId INT, @CenterId INT)
RETURNS TABLE
AS
RETURN
    SELECT r.roleId
    FROM dbo.RoleMaster r
    WHERE r.isActive = 1
      AND (r.centerId = @CenterId
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(r.mappingCenters, ''), ',') x
                      WHERE TRY_CAST(x.value AS INT) = @CenterId))
      AND EXISTS (SELECT 1 FROM dbo.UserRoleMapping m
                  WHERE m.centerId = @CenterId
                    AND m.roleId = r.roleId
                    AND ((m.typeId = 1 AND m.targetId = @UserId)
                         OR (m.typeId = 2 AND m.targetId IN
                                (SELECT groupId FROM dbo.fn_UserCenterGroups(@UserId, @CenterId)))));
