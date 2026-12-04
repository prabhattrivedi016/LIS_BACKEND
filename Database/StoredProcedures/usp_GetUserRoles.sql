CREATE OR ALTER PROCEDURE dbo.usp_GetUserRoles
    @UserId   INT,   -- the logged-in user (access token)
    @CenterId INT    -- the branch the user works in
AS
BEGIN
    SET NOCOUNT ON;

    -- the roles granted to the user (or the user's groups) in User Authorization > Roles,
    -- active and working in the branch (see dbo.fn_UserCenterRoles)
    SELECT r.roleId, r.roleName, r.faIconId, r.faIconName, r.faIconClass
    FROM dbo.RoleMaster r
    JOIN dbo.fn_UserCenterRoles(@UserId, @CenterId) ur ON ur.roleId = r.roleId
    ORDER BY r.roleName
    OPTION (RECOMPILE);
END
