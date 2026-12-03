CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateDoctorDepartmentMaster
    @DepartmentId   INT          = 0,     -- 0 = create, > 0 = update that department
    @DepartmentName VARCHAR(100),
    @IsActive   BIT          = 1,
    @ModifiedBy VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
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
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @DepartmentId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.DoctorDepartmentMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE departmentId = @DepartmentId)
            SET @Result = -1;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DoctorDepartmentMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE departmentName = @DepartmentName AND departmentId <> @DepartmentId)
            SET @Result = -2;
        ELSE IF @DepartmentId = 0
        BEGIN
            INSERT INTO dbo.DoctorDepartmentMaster (departmentName, isActive, createdBy)
            VALUES (@DepartmentName, @IsActive, @ModifiedBy);

            SET @DepartmentId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.DoctorDepartmentMaster SET
                departmentName = @DepartmentName,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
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
