CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateDepartmentMaster
    @DepartmentId        INT          = 0,     -- 0 = create, > 0 = update that department
    @DepartmentName      VARCHAR(100),
    @DepartmentCode      VARCHAR(10),
    @ReportFormatId      INT          = NULL,  -- DepartmentOptionMaster 'reportFormat' (NULL = none)
    @HeadId              INT          = NULL,  -- DepartmentOptionMaster 'head' (NULL = none)
    @PrintOnSeparatePage BIT          = 1,
    @PrintPatientPhoto   BIT          = 1,
    @ReportFooterNote    VARCHAR(500) = NULL,
    @IsActive            BIT          = 1,
    @ModifiedBy          VARCHAR(50)  = NULL   -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, DepartmentId
        Result  1 = created   (DepartmentId = new id)
        Result  2 = updated
        Result -1 = department not found (update case)
        Result -2 = departmentName already used by another department
        Result -3 = departmentCode already used by another department
        Result -4 = reportFormatId is not a report format option
        Result -5 = headId is not a department head option
    */
    DECLARE @Result INT;
    DECLARE @ReportFormat VARCHAR(100), @Head VARCHAR(100);

    SELECT @ReportFormat = optionName FROM dbo.DepartmentOptionMaster
    WHERE optionId = @ReportFormatId AND optionType = 'reportFormat';
    SELECT @Head = optionName FROM dbo.DepartmentOptionMaster
    WHERE optionId = @HeadId AND optionType = 'head';

    BEGIN TRY
        BEGIN TRAN;

        IF @DepartmentId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.DepartmentMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE departmentId = @DepartmentId)
            SET @Result = -1;
        ELSE IF @ReportFormatId IS NOT NULL AND @ReportFormat IS NULL
            SET @Result = -4;
        ELSE IF @HeadId IS NOT NULL AND @Head IS NULL
            SET @Result = -5;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DepartmentMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE departmentName = @DepartmentName AND departmentId <> @DepartmentId)
            SET @Result = -2;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DepartmentMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE departmentCode = @DepartmentCode AND departmentId <> @DepartmentId)
            SET @Result = -3;
        ELSE IF @DepartmentId = 0
        BEGIN
            INSERT INTO dbo.DepartmentMaster
                (departmentName, departmentCode, reportFormatId, reportFormat, headId, head,
                 printOnSeparatePage, printPatientPhoto, reportFooterNote, isActive, createdBy)
            VALUES
                (@DepartmentName, @DepartmentCode, @ReportFormatId, @ReportFormat, @HeadId, @Head,
                 @PrintOnSeparatePage, @PrintPatientPhoto, @ReportFooterNote, @IsActive, @ModifiedBy);

            SET @DepartmentId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.DepartmentMaster SET
                departmentName      = @DepartmentName,
                departmentCode      = @DepartmentCode,
                reportFormatId      = @ReportFormatId,
                reportFormat        = @ReportFormat,
                headId              = @HeadId,
                head                = @Head,
                printOnSeparatePage = @PrintOnSeparatePage,
                printPatientPhoto   = @PrintPatientPhoto,
                reportFooterNote    = @ReportFooterNote,
                isActive            = @IsActive,
                modifiedBy          = @ModifiedBy,
                modifiedOn          = SYSDATETIME()
            WHERE departmentId = @DepartmentId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @DepartmentId AS DepartmentId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
