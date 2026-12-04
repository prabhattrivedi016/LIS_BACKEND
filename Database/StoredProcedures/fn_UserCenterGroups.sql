-- The active user groups of a center that a user belongs to (Group Wise authorization).
CREATE OR ALTER FUNCTION dbo.fn_UserCenterGroups (@UserId INT, @CenterId INT)
RETURNS TABLE
AS
RETURN
    SELECT g.groupId
    FROM dbo.UserGroupMaster g
    JOIN dbo.UserGroupUserMapping gu ON gu.groupId = g.groupId
    WHERE g.centerId = @CenterId
      AND g.isActive = 1
      AND gu.userId = @UserId;
