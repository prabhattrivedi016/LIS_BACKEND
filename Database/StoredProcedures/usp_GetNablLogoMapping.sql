CREATE OR ALTER PROCEDURE dbo.usp_GetNablLogoMapping
    @NablId INT = NULL, @CenterId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT n.nablId, n.centerId, n.departmentId, d.departmentName, n.investigationId, i.investigationName,
           CAST(n.useDefaultLogo AS INT) AS useDefaultLogo,
           n.createdBy, n.createdOn, n.lastModifiedBy, n.lastModifiedOn, n.ipAddress, n.uniqueId
    FROM dbo.NablLogoMapping n
    LEFT JOIN dbo.DepartmentMaster d ON d.departmentId = n.departmentId
    LEFT JOIN dbo.InvestigationMaster i ON i.investigationId = n.investigationId
    WHERE (@NablId IS NULL OR n.nablId = @NablId)
      AND (@CenterId IS NULL OR n.centerId = @CenterId)
    ORDER BY n.centerId, d.departmentName, i.investigationName
    OPTION (RECOMPILE);
END
