CREATE OR ALTER PROCEDURE dbo.usp_GetUserAuthorization
    @Section  VARCHAR(20),   -- 'roles' | 'pageAccess' | 'userRights'
    @CenterId INT,
    @TypeId   TINYINT,       -- 1 = User Wise (targetId = userId), 2 = Group Wise (targetId = groupId)
    @TargetId INT,
    @RoleId   INT = 0        -- pageAccess / userRights: the role, 0 = every role; roles: always 0
AS
BEGIN
    SET NOCOUNT ON;

    -- the granted item ids of one section for a user / group in a center (one column: itemId)
    IF @Section = 'roles'
        SELECT roleId AS itemId FROM dbo.UserRoleMapping
        WHERE centerId = @CenterId AND typeId = @TypeId AND targetId = @TargetId
        ORDER BY roleId;
    ELSE IF @Section = 'pageAccess'
        SELECT subMenuId AS itemId FROM dbo.UserMenuMapping
        WHERE centerId = @CenterId AND typeId = @TypeId AND targetId = @TargetId AND roleId = @RoleId
        ORDER BY subMenuId;
    ELSE IF @Section = 'userRights'
        SELECT userRightId AS itemId FROM dbo.UserRightMapping
        WHERE centerId = @CenterId AND typeId = @TypeId AND targetId = @TargetId AND roleId = @RoleId
        ORDER BY userRightId;
    ELSE
        SELECT CAST(NULL AS INT) AS itemId WHERE 1 = 0;
END
