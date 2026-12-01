CREATE OR ALTER PROCEDURE dbo.usp_GetUserLoginBranches
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- The branches (centers) a user may log in to: the ids in UserMaster.ActiveInCenters
    -- ("1,4,6") whose center exists and is active.
    SELECT c.centerId, c.centerName
    FROM dbo.UserMaster u
    CROSS APPLY STRING_SPLIT(ISNULL(u.ActiveInCenters, ''), ',') s
    JOIN dbo.CenterMaster c ON c.centerId = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
    WHERE u.UserId = @UserId
      AND c.isActive = 1
    ORDER BY c.centerName;
END
