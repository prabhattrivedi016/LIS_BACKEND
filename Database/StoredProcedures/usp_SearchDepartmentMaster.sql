CREATE OR ALTER PROCEDURE dbo.usp_SearchDepartmentMaster
    @FromDate       DATE         = NULL,  -- createdOn on or after this date
    @ToDate         DATE         = NULL,  -- createdOn on or before this date (whole day included)
    @DepartmentName VARCHAR(100) = NULL,  -- partial match
    @DepartmentCode VARCHAR(10)  = NULL,  -- partial match
    @ReportFormatId INT          = NULL,  -- exact
    @HeadId         INT          = NULL,  -- exact
    @IsActive       BIT          = NULL   -- exact
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. The API escapes LIKE wildcards (%, _, [).
    -- Same columns as dbo.usp_GetDepartmentMaster.
    SELECT departmentId, departmentName, departmentCode,
           reportFormatId, reportFormat, headId, head,
           CAST(printOnSeparatePage AS INT) AS printOnSeparatePage,
           CAST(printPatientPhoto AS INT)   AS printPatientPhoto,
           reportFooterNote,
           CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.DepartmentMaster
    WHERE (@FromDate       IS NULL OR createdOn >= @FromDate)
      AND (@ToDate         IS NULL OR createdOn <  DATEADD(DAY, 1, @ToDate))
      AND (@DepartmentName IS NULL OR departmentName LIKE '%' + @DepartmentName + '%')
      AND (@DepartmentCode IS NULL OR departmentCode LIKE '%' + @DepartmentCode + '%')
      AND (@ReportFormatId IS NULL OR reportFormatId = @ReportFormatId)
      AND (@HeadId         IS NULL OR headId = @HeadId)
      AND (@IsActive       IS NULL OR isActive = @IsActive)
    ORDER BY departmentId
    OPTION (RECOMPILE);
END
