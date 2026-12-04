CREATE OR ALTER PROCEDURE dbo.usp_SaveRoleWiseMenuMapping
    @CenterId   INT,
    @RoleId     INT,
    @SubMenuIds VARCHAR(MAX),          -- the role's pages after the save, comma separated ('' = none)
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result
        Result  1 = saved (the role's pages in the center are replaced)
        Result -1 = centerId is not an existing center
        Result -2 = roleId is not an existing role
        Result -3 = subMenuIds has an id that is not a sub menu
    */
    DECLARE @Ids TABLE (subMenuId INT NULL);
    INSERT INTO @Ids (subMenuId)
    SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(ISNULL(@SubMenuIds, ''), ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
    BEGIN
        SELECT -1 AS Result;
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.RoleMaster WHERE roleId = @RoleId)
    BEGIN
        SELECT -2 AS Result;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM @Ids i
               WHERE i.subMenuId IS NULL
                  OR NOT EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster s WHERE s.subMenuId = i.subMenuId))
    BEGIN
        SELECT -3 AS Result;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRAN;

        DELETE FROM dbo.RoleMenuMapping
        WHERE centerId = @CenterId AND roleId = @RoleId
          AND subMenuId NOT IN (SELECT subMenuId FROM @Ids);

        INSERT INTO dbo.RoleMenuMapping (centerId, roleId, subMenuId, createdBy)
        SELECT @CenterId, @RoleId, i.subMenuId, @ModifiedBy
        FROM @Ids i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.RoleMenuMapping m
                          WHERE m.centerId = @CenterId AND m.roleId = @RoleId AND m.subMenuId = i.subMenuId);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH

    SELECT 1 AS Result;
END
