CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateSendReportCopyMaster
    @SendReportId INT          = 0,     -- 0 = create, > 0 = update that option
    @ReportName   VARCHAR(100),
    @IsActive     BIT          = 1,
    @ModifiedBy   VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SendReportId
        Result  1 = created   (SendReportId = new id)
        Result  2 = updated
        Result -1 = option not found (update case)
        Result -2 = reportName already used by another option
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @SendReportId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.SendReportCopyMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE sendReportId = @SendReportId)
            SET @Result = -1;
        ELSE IF EXISTS (SELECT 1 FROM dbo.SendReportCopyMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE reportName = @ReportName AND sendReportId <> @SendReportId)
            SET @Result = -2;
        ELSE IF @SendReportId = 0
        BEGIN
            INSERT INTO dbo.SendReportCopyMaster (reportName, isActive, createdBy)
            VALUES (@ReportName, @IsActive, @ModifiedBy);

            SET @SendReportId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.SendReportCopyMaster SET
                reportName     = @ReportName,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE sendReportId = @SendReportId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @SendReportId AS SendReportId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
