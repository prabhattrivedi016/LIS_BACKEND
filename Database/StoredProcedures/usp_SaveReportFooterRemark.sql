CREATE OR ALTER PROCEDURE dbo.usp_SaveReportFooterRemark
    @RemarkId INT = 0, @TestName VARCHAR(100), @Remark VARCHAR(500), @IsActive BIT = 1,
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    -- Returns Result, Id:  1 created, 2 updated, -1 not found, -2 the test already has a footer remark
    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;
        IF @RemarkId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.ReportFooterRemarkMaster WITH (UPDLOCK, HOLDLOCK) WHERE remarkId = @RemarkId)
            SET @Result = -1;
        ELSE IF EXISTS (SELECT 1 FROM dbo.ReportFooterRemarkMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE testName = @TestName AND remarkId <> @RemarkId)
            SET @Result = -2;
        ELSE IF @RemarkId = 0
        BEGIN
            INSERT INTO dbo.ReportFooterRemarkMaster (testName, remark, isActive, createdBy)
            VALUES (@TestName, @Remark, @IsActive, @ModifiedBy);
            SET @RemarkId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.ReportFooterRemarkMaster SET testName = @TestName, remark = @Remark, isActive = @IsActive,
                lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
            WHERE remarkId = @RemarkId;
            SET @Result = 2;
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, @RemarkId AS Id;
END
