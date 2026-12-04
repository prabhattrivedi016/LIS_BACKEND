CREATE OR ALTER PROCEDURE dbo.usp_GetRoleWiseMenuMapping
    @CenterId INT,
    @RoleId   INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Page Mapping: the sub menus the role sees in the center
    SELECT m.subMenuId
    FROM dbo.RoleMenuMapping m
    WHERE m.centerId = @CenterId AND m.roleId = @RoleId
    ORDER BY m.subMenuId;
END
