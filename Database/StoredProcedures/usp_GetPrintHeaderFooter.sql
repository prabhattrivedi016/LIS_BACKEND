CREATE OR ALTER PROCEDURE dbo.usp_GetPrintHeaderFooter
    @HeaderId INT = NULL, @CenterId INT = NULL, @RoleId INT = NULL, @TypeId INT = NULL, @IsHeader BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Print Settings > Header-Footer (centerId / roleId 0 = Default)
    SELECT headerId, centerId, roleId, typeId, CAST(isHeader AS INT) AS isHeader, headerBody,
           CAST(isActive AS INT) AS isActive, createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.PrintHeaderFooterMaster
    WHERE (@HeaderId IS NULL OR headerId = @HeaderId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@RoleId IS NULL OR roleId = @RoleId)
      AND (@TypeId IS NULL OR typeId = @TypeId)
      AND (@IsHeader IS NULL OR isHeader = @IsHeader)
    ORDER BY centerId, roleId, typeId, isHeader DESC
    OPTION (RECOMPILE);
END
