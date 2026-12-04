CREATE OR ALTER PROCEDURE dbo.usp_GetUserRightMaster
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- the user rights that can be granted (User Authorization > User Rights)
    SELECT userRightId, userRightName, description, CAST(isActive AS INT) AS isActive
    FROM dbo.UserRightMaster
    WHERE (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY userRightId;
END
