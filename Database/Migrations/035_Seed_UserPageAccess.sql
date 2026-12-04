-- The sidebar now shows only the pages GRANTED in User Authorization > Page Access (within the
-- role's Page Mapping, see dbo.fn_UserNavigationPages). So nobody loses their menus, every user
-- (User Wise) is granted the pages mapped to each role they have, per center and role.
-- Runs only while dbo.UserMenuMapping is empty. Safe to run more than once.

IF NOT EXISTS (SELECT 1 FROM dbo.UserMenuMapping)
BEGIN
    INSERT INTO dbo.UserMenuMapping (centerId, typeId, targetId, roleId, subMenuId, createdBy)
    SELECT ur.centerId, 1, ur.targetId, ur.roleId, rm.subMenuId, 'system'
    FROM dbo.UserRoleMapping ur
    JOIN dbo.RoleMenuMapping rm ON rm.centerId = ur.centerId AND rm.roleId = ur.roleId
    WHERE ur.typeId = 1;
END
GO
