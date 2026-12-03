CREATE OR ALTER PROCEDURE dbo.usp_GetSalesMaster
    @SalesId  INT = NULL,
    @CenterId INT = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- ipAddress is never returned.
    SELECT
        salesId, centerId, salesCode, salesName, mobile, email,
        isMobileVerified, isEmailVerified, isActive,
        createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.SalesMaster
    WHERE (@SalesId IS NULL OR salesId = @SalesId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY salesName
    OPTION (RECOMPILE);
END
