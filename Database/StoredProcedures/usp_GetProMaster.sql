CREATE OR ALTER PROCEDURE dbo.usp_GetProMaster
    @ProId    INT = NULL,  -- one PRO
    @CenterId INT = NULL,  -- that center's PROs
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT proId, centerId, proName, contact, CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.ProMaster
    WHERE (@ProId IS NULL OR proId = @ProId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY proName
    OPTION (RECOMPILE);
END
