CREATE OR ALTER PROCEDURE dbo.usp_GetDepartmentMaster
    @DepartmentId INT = NULL,
    @IsActive     BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT departmentId, departmentName, departmentCode,
           reportFormatId, reportFormat, headId, head,
           CAST(printOnSeparatePage AS INT) AS printOnSeparatePage,
           CAST(printPatientPhoto AS INT)   AS printPatientPhoto,
           reportFooterNote,
           CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.DepartmentMaster
    WHERE (@DepartmentId IS NULL OR departmentId = @DepartmentId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY departmentId
    OPTION (RECOMPILE);
END
