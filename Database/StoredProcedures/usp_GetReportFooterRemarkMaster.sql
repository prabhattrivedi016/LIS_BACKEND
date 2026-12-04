CREATE OR ALTER PROCEDURE dbo.usp_GetReportFooterRemarkMaster
    @RemarkId INT = NULL, @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT remarkId, testName, remark, CAST(isActive AS INT) AS isActive, createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.ReportFooterRemarkMaster
    WHERE (@RemarkId IS NULL OR remarkId = @RemarkId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY testName
    OPTION (RECOMPILE);
END
