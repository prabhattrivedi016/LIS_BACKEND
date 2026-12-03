CREATE OR ALTER PROCEDURE dbo.usp_GetSendReportCopyMaster
    @SendReportId INT = NULL,  -- one option
    @IsActive     BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT sendReportId, reportName, isActive, createdBy, createdOn,
           lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.SendReportCopyMaster
    WHERE (@SendReportId IS NULL OR sendReportId = @SendReportId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY reportName
    OPTION (RECOMPILE);
END
