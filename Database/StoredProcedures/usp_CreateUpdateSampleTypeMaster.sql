CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateSampleTypeMaster
    @SampleTypeId     INT          = 0,     -- 0 = create, > 0 = update
    @SampleTypeName   VARCHAR(100),
    @ContainerColorId INT,
    @IsActive         BIT          = 1,
    @ModifiedBy       VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SampleTypeId
        Result  1 = created, 2 = updated
        Result -1 = sample type not found (update case)
        Result -2 = sampleTypeName already used by another sample type
        Result -3 = containerColorId is not an active container colour
      ipAddress is written by the table's audit trigger (migration 999).
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @SampleTypeId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.SampleTypeMaster WITH (UPDLOCK, HOLDLOCK)
                                              WHERE sampleTypeId = @SampleTypeId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.SampleContainerColorMaster
                            WHERE colorId = @ContainerColorId AND isActive = 1)
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.SampleTypeMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE sampleTypeName = @SampleTypeName AND sampleTypeId <> @SampleTypeId)
            SET @Result = -2;
        ELSE IF @SampleTypeId = 0
        BEGIN
            INSERT INTO dbo.SampleTypeMaster (sampleTypeName, containerColorId, isActive, createdBy)
            VALUES (@SampleTypeName, @ContainerColorId, @IsActive, @ModifiedBy);
            SET @SampleTypeId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.SampleTypeMaster SET
                sampleTypeName   = @SampleTypeName,
                containerColorId = @ContainerColorId,
                isActive         = @IsActive,
                lastModifiedBy   = @ModifiedBy,
                lastModifiedOn   = SYSDATETIME()
            WHERE sampleTypeId = @SampleTypeId;
            SET @Result = 2;
        END

        COMMIT;
        SELECT @Result AS Result, @SampleTypeId AS SampleTypeId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
