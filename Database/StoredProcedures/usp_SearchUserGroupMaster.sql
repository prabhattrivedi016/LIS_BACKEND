CREATE OR ALTER PROCEDURE dbo.usp_SearchUserGroupMaster
    @CenterId  INT         = NULL,  -- that center's groups
    @FromDate  DATE        = NULL,  -- createdOn on or after this date
    @ToDate    DATE        = NULL,  -- createdOn on or before this date (whole day included)
    @GroupName VARCHAR(50) = NULL,  -- partial match
    @UserId    INT         = NULL,  -- groups this user is mapped to
    @IsActive  BIT         = NULL   -- exact
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. The API escapes LIKE wildcards (%, _, [).
    -- Same columns as dbo.usp_GetUserGroupMaster.
    SELECT g.groupId, g.centerId, g.groupName, CAST(g.isActive AS INT) AS isActive,
           (SELECT STRING_AGG(CAST(m.userId AS VARCHAR(12)), ',') WITHIN GROUP (ORDER BY m.userId)
            FROM dbo.UserGroupUserMapping m
            WHERE m.groupId = g.groupId) AS mappedUserIds,
           g.createdBy, g.createdOn, g.lastModifiedBy, g.lastModifiedOn, g.uniqueId
    FROM dbo.UserGroupMaster g
    WHERE (@CenterId  IS NULL OR g.centerId = @CenterId)
      AND (@FromDate  IS NULL OR g.createdOn >= @FromDate)
      AND (@ToDate    IS NULL OR g.createdOn <  DATEADD(DAY, 1, @ToDate))
      AND (@GroupName IS NULL OR g.groupName LIKE '%' + @GroupName + '%')
      AND (@UserId    IS NULL OR EXISTS (SELECT 1 FROM dbo.UserGroupUserMapping m
                                         WHERE m.groupId = g.groupId AND m.userId = @UserId))
      AND (@IsActive  IS NULL OR g.isActive = @IsActive)
    ORDER BY g.groupName
    OPTION (RECOMPILE);
END
