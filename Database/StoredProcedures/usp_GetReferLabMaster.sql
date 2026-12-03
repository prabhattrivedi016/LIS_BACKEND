CREATE OR ALTER PROCEDURE dbo.usp_GetReferLabMaster
    @ReferLabId INT = NULL,  -- one refer lab
    @CenterId   INT = NULL,  -- that center's refer labs
    @IsActive   BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT referLabId, centerId, referLabName, contactPerson, contactNumber, address,
           CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.ReferLabMaster
    WHERE (@ReferLabId IS NULL OR referLabId = @ReferLabId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY referLabName
    OPTION (RECOMPILE);
END
