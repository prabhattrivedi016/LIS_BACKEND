CREATE OR ALTER PROCEDURE dbo.usp_GetInvestigationMaster
    @IsActive     BIT = NULL,  -- 1 = active, 0 = inactive, NULL = all
    @DepartmentId INT = NULL   -- that department's tests (Print Settings > NABL Logo)
AS
BEGIN
    SET NOCOUNT ON;

    -- the investigations (Lab Master > Investigation Comment, Print Settings > NABL Logo)
    SELECT investigationId, investigationCode, investigationName, departmentId, CAST(isActive AS INT) AS isActive
    FROM dbo.InvestigationMaster
    WHERE (@IsActive IS NULL OR isActive = @IsActive)
      AND (@DepartmentId IS NULL OR departmentId = @DepartmentId)
    ORDER BY investigationName
    OPTION (RECOMPILE);
END
