-- The pages (sub menus) a user sees in a center while working as a role (as in HIS):
-- pages of the role's Page Mapping (dbo.RoleMenuMapping) that are GRANTED to the user or one of
-- the user's groups in User Authorization > Page Access (dbo.UserMenuMapping, for that role or
-- for every role = 0). Only active pages of active tabs, and nothing when the role is not one of
-- the user's roles in the center.
CREATE OR ALTER FUNCTION dbo.fn_UserNavigationPages (@UserId INT, @CenterId INT, @RoleId INT)
RETURNS TABLE
AS
RETURN
    SELECT sm.subMenuId
    FROM dbo.NavigationSubMenuMaster sm
    JOIN dbo.NavigationTabMaster t ON t.tabId = sm.tabId
    WHERE sm.isActive = 1
      AND t.isActive = 1
      AND EXISTS (SELECT 1 FROM dbo.fn_UserCenterRoles(@UserId, @CenterId) ur WHERE ur.roleId = @RoleId)
      AND EXISTS (SELECT 1 FROM dbo.RoleMenuMapping rm
                  WHERE rm.centerId = @CenterId AND rm.roleId = @RoleId AND rm.subMenuId = sm.subMenuId)
      AND EXISTS (SELECT 1 FROM dbo.UserMenuMapping um
                  WHERE um.centerId = @CenterId
                    AND um.subMenuId = sm.subMenuId
                    AND um.roleId IN (0, @RoleId)
                    AND ((um.typeId = 1 AND um.targetId = @UserId)
                         OR (um.typeId = 2 AND um.targetId IN
                                (SELECT groupId FROM dbo.fn_UserCenterGroups(@UserId, @CenterId)))));
