CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateDoctorSpecializationMaster
    @SpecializationId   INT          = 0,     -- 0 = create, > 0 = update that specialization
    @SpecializationName VARCHAR(100),
    @IsActive   BIT          = 1,
    @ModifiedBy VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SpecializationId
        Result  1 = created   (SpecializationId = new id)
        Result  2 = updated
        Result -1 = specialization not found (update case)
        Result -2 = specializationName already used by another specialization
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @SpecializationId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.DoctorSpecializationMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE specializationId = @SpecializationId)
            SET @Result = -1;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DoctorSpecializationMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE specializationName = @SpecializationName AND specializationId <> @SpecializationId)
            SET @Result = -2;
        ELSE IF @SpecializationId = 0
        BEGIN
            INSERT INTO dbo.DoctorSpecializationMaster (specializationName, isActive, createdBy)
            VALUES (@SpecializationName, @IsActive, @ModifiedBy);

            SET @SpecializationId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.DoctorSpecializationMaster SET
                specializationName = @SpecializationName,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE specializationId = @SpecializationId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @SpecializationId AS SpecializationId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
