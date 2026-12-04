CREATE OR ALTER PROCEDURE dbo.usp_SaveUserAuthorization
    @Section    VARCHAR(20),          -- 'roles' | 'pageAccess' | 'userRights'
    @CenterId   INT,
    @TypeId     TINYINT,              -- 1 = User Wise (targetId = userId), 2 = Group Wise (targetId = groupId)
    @TargetId   INT,
    @RoleId     INT          = 0,     -- pageAccess / userRights: the role, 0 = every role; roles: 0
    @ItemIds    VARCHAR(MAX),         -- the granted ids after the save, comma separated ('' = none)
    @ModifiedBy VARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Replaces the grants of one section for a user / group in a center.
      Returns one row: Result
        Result  1 = saved
        Result -1 = centerId is not an existing center
        Result -2 = the user does not exist (typeId 1) or the group is not a group of the center (typeId 2)
        Result -3 = roleId is not an existing role (or not 0 for the roles section)
        Result -4 = itemIds has an id that is not a role / sub menu / user right
        Result -5 = unknown section or typeId
    */
    DECLARE @Ids TABLE (itemId INT NULL);
    INSERT INTO @Ids (itemId)
    SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(ISNULL(@ItemIds, ''), ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    DECLARE @Result INT = 1;

    IF @Section NOT IN ('roles', 'pageAccess', 'userRights') OR @TypeId NOT IN (1, 2)
        SET @Result = -5;
    ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
        SET @Result = -1;
    ELSE IF (@TypeId = 1 AND NOT EXISTS (SELECT 1 FROM dbo.UserMaster WHERE userId = @TargetId))
         OR (@TypeId = 2 AND NOT EXISTS (SELECT 1 FROM dbo.UserGroupMaster
                                         WHERE groupId = @TargetId AND centerId = @CenterId))
        SET @Result = -2;
    ELSE IF (@Section = 'roles' AND @RoleId <> 0)
         OR (@RoleId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.RoleMaster WHERE roleId = @RoleId))
        SET @Result = -3;
    ELSE IF EXISTS (SELECT 1 FROM @Ids i
                    WHERE i.itemId IS NULL
                       OR (@Section = 'roles'
                           AND NOT EXISTS (SELECT 1 FROM dbo.RoleMaster x WHERE x.roleId = i.itemId))
                       OR (@Section = 'pageAccess'
                           AND NOT EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster x WHERE x.subMenuId = i.itemId))
                       OR (@Section = 'userRights'
                           AND NOT EXISTS (SELECT 1 FROM dbo.UserRightMaster x WHERE x.userRightId = i.itemId)))
        SET @Result = -4;

    IF @Result <> 1
    BEGIN
        SELECT @Result AS Result;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRAN;

        IF @Section = 'roles'
        BEGIN
            DELETE FROM dbo.UserRoleMapping
            WHERE centerId = @CenterId AND typeId = @TypeId AND targetId = @TargetId
              AND roleId NOT IN (SELECT itemId FROM @Ids);

            INSERT INTO dbo.UserRoleMapping (centerId, typeId, targetId, roleId, createdBy)
            SELECT @CenterId, @TypeId, @TargetId, i.itemId, @ModifiedBy
            FROM @Ids i
            WHERE NOT EXISTS (SELECT 1 FROM dbo.UserRoleMapping m
                              WHERE m.centerId = @CenterId AND m.typeId = @TypeId
                                AND m.targetId = @TargetId AND m.roleId = i.itemId);
        END
        ELSE IF @Section = 'pageAccess'
        BEGIN
            DELETE FROM dbo.UserMenuMapping
            WHERE centerId = @CenterId AND typeId = @TypeId AND targetId = @TargetId AND roleId = @RoleId
              AND subMenuId NOT IN (SELECT itemId FROM @Ids);

            INSERT INTO dbo.UserMenuMapping (centerId, typeId, targetId, roleId, subMenuId, createdBy)
            SELECT @CenterId, @TypeId, @TargetId, @RoleId, i.itemId, @ModifiedBy
            FROM @Ids i
            WHERE NOT EXISTS (SELECT 1 FROM dbo.UserMenuMapping m
                              WHERE m.centerId = @CenterId AND m.typeId = @TypeId AND m.targetId = @TargetId
                                AND m.roleId = @RoleId AND m.subMenuId = i.itemId);
        END
        ELSE
        BEGIN
            DELETE FROM dbo.UserRightMapping
            WHERE centerId = @CenterId AND typeId = @TypeId AND targetId = @TargetId AND roleId = @RoleId
              AND userRightId NOT IN (SELECT itemId FROM @Ids);

            INSERT INTO dbo.UserRightMapping (centerId, typeId, targetId, roleId, userRightId, createdBy)
            SELECT @CenterId, @TypeId, @TargetId, @RoleId, i.itemId, @ModifiedBy
            FROM @Ids i
            WHERE NOT EXISTS (SELECT 1 FROM dbo.UserRightMapping m
                              WHERE m.centerId = @CenterId AND m.typeId = @TypeId AND m.targetId = @TargetId
                                AND m.roleId = @RoleId AND m.userRightId = i.itemId);
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH

    SELECT 1 AS Result;
END
