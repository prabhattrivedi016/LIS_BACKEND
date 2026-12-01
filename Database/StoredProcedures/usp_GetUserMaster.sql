CREATE OR ALTER PROCEDURE dbo.usp_GetUserMaster
    @UserId   INT = NULL,   -- NULL = all users
    @IsActive BIT = NULL    -- NULL = active and inactive
AS
BEGIN
    SET NOCOUNT ON;

    -- Password hashes and IpAddress are never returned.
    SELECT
        u.UserId, u.Name, u.UserName, u.Gender, u.Dob, u.Contact, u.Email, u.Address,
        u.IsActive, u.IsMultiLogin, u.ActiveInCenters, u.LoginType, pl.value AS LoginTypeName,
        u.CreatedBy, u.CreatedOn, u.LastModifiedBy, u.LastModifiedOn, u.uniqueId,
        -- 1 = a profile password is set (the hash itself is never returned)
        CAST(CASE WHEN u.ProfilePasswordHash IS NULL OR u.ProfilePasswordHash = '' THEN 0 ELSE 1 END AS INT) AS HasProfilePassword
    FROM dbo.UserMaster u
    LEFT JOIN dbo.PickListMaster pl ON pl.id = u.LoginType AND pl.name = 'loginType'
    WHERE (@UserId   IS NULL OR u.UserId   = @UserId)
      AND (@IsActive IS NULL OR u.IsActive = @IsActive)
    ORDER BY u.UserId;
END
