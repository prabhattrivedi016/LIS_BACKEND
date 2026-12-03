CREATE OR ALTER PROCEDURE dbo.usp_GetUserGroupMaster
    @GroupId  INT = NULL,  -- one group
    @CenterId INT = NULL,  -- that center's groups
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- mappedUserIds = the group's users, comma separated ("1,4"; NULL = none)
    SELECT g.groupId, g.centerId, g.groupName, CAST(g.isActive AS INT) AS isActive,
           (SELECT STRING_AGG(CAST(m.userId AS VARCHAR(12)), ',') WITHIN GROUP (ORDER BY m.userId)
            FROM dbo.UserGroupUserMapping m
            WHERE m.groupId = g.groupId) AS mappedUserIds,
           g.createdBy, g.createdOn, g.lastModifiedBy, g.lastModifiedOn, g.uniqueId
    FROM dbo.UserGroupMaster g
    WHERE (@GroupId IS NULL OR g.groupId = @GroupId)
      AND (@CenterId IS NULL OR g.centerId = @CenterId)
      AND (@IsActive IS NULL OR g.isActive = @IsActive)
    ORDER BY g.groupName
    OPTION (RECOMPILE);
END
