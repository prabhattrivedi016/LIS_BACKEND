CREATE OR ALTER PROCEDURE dbo.usp_SearchCenterMaster
    @FromDate          DATE         = NULL,   -- createdOn on or after this date
    @ToDate            DATE         = NULL,   -- createdOn on or before this date (whole day included)
    @CenterName        VARCHAR(250) = NULL,   -- partial match
    @CenterCode        VARCHAR(10)  = NULL,   -- partial match
    @IsActive          BIT          = NULL,   -- exact
    @Address           VARCHAR(250) = NULL,   -- partial match
    @Pincode           VARCHAR(10)  = NULL,   -- partial match
    @CenterType        INT          = NULL,   -- exact
    @Email             VARCHAR(200) = NULL,   -- partial match
    @Contact           VARCHAR(15)  = NULL    -- partial match
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. Text filters are "contains" matches;
    -- the API escapes LIKE wildcards (%, _, [) before calling this SP.
    SELECT
        centerId, centerName, centerCode, email, contact, centerType, homeCenterId,
        activeInBranches, address, pincode, isActive, createdOn, updatedOn, uniqueId,
        createdBy, lastModifiedBy
    FROM dbo.CenterMaster
    WHERE (@FromDate   IS NULL OR createdOn >= @FromDate)
      AND (@ToDate     IS NULL OR createdOn <  DATEADD(DAY, 1, @ToDate))
      AND (@CenterName IS NULL OR centerName LIKE '%' + @CenterName + '%')
      AND (@CenterCode IS NULL OR centerCode LIKE '%' + @CenterCode + '%')
      AND (@IsActive   IS NULL OR isActive = @IsActive)
      AND (@Address    IS NULL OR address    LIKE '%' + @Address + '%')
      AND (@Pincode    IS NULL OR pincode    LIKE '%' + @Pincode + '%')
      AND (@CenterType IS NULL OR centerType = @CenterType)
      AND (@Email      IS NULL OR email      LIKE '%' + @Email + '%')
      AND (@Contact    IS NULL OR contact    LIKE '%' + @Contact + '%')
    ORDER BY centerId
    OPTION (RECOMPILE);
END
