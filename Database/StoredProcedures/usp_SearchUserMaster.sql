CREATE OR ALTER PROCEDURE dbo.usp_SearchUserMaster
    @FromDate  DATE          = NULL,   -- CreatedOn on or after this date
    @ToDate    DATE          = NULL,   -- CreatedOn on or before this date (whole day included)
    @Name      NVARCHAR(200) = NULL,   -- partial match
    @UserName  VARCHAR(50)   = NULL,   -- partial match
    @Gender    VARCHAR(10)   = NULL,   -- exact
    @Contact   VARCHAR(10)   = NULL,   -- partial match
    @Email     NVARCHAR(300) = NULL,   -- partial match
    @Address   NVARCHAR(500) = NULL,   -- partial match
    @IsActive  BIT           = NULL,   -- exact
    @LoginType INT           = NULL,   -- exact (PickListMaster id)
    @IsMultiLogin BIT        = NULL    -- exact
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. The API escapes LIKE wildcards (%, _, [).
    SELECT
        u.UserId, u.Name, u.UserName, u.Gender, u.Dob, u.Contact, u.Email, u.Address,
        u.IsActive, u.IsMultiLogin, u.ActiveInCenters, u.LoginType, pl.value AS LoginTypeName,
        u.CreatedBy, u.CreatedOn, u.LastModifiedBy, u.LastModifiedOn, u.uniqueId,
        -- 1 = a profile password is set (the hash itself is never returned)
        CAST(CASE WHEN u.ProfilePasswordHash IS NULL OR u.ProfilePasswordHash = '' THEN 0 ELSE 1 END AS INT) AS HasProfilePassword
    FROM dbo.UserMaster u
    LEFT JOIN dbo.PickListMaster pl ON pl.id = u.LoginType AND pl.name = 'loginType'
    WHERE (@FromDate  IS NULL OR u.CreatedOn >= @FromDate)
      AND (@ToDate    IS NULL OR u.CreatedOn <  DATEADD(DAY, 1, @ToDate))
      AND (@Name      IS NULL OR u.Name     LIKE '%' + @Name + '%')
      AND (@UserName  IS NULL OR u.UserName LIKE '%' + @UserName + '%')
      AND (@Gender    IS NULL OR u.Gender   = @Gender)
      AND (@Contact   IS NULL OR u.Contact  LIKE '%' + @Contact + '%')
      AND (@Email     IS NULL OR u.Email    LIKE '%' + @Email + '%')
      AND (@Address   IS NULL OR u.Address  LIKE '%' + @Address + '%')
      AND (@IsActive  IS NULL OR u.IsActive = @IsActive)
      AND (@LoginType IS NULL OR u.LoginType = @LoginType)
      AND (@IsMultiLogin IS NULL OR u.IsMultiLogin = @IsMultiLogin)
    ORDER BY u.UserId
    OPTION (RECOMPILE);
END
