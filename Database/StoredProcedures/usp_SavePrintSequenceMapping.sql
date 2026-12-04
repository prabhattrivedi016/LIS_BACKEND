CREATE OR ALTER PROCEDURE dbo.usp_SavePrintSequenceMapping
    @MappingId INT = 0, @CenterId INT, @RoleId INT, @SequenceType VARCHAR(20), @SequenceId INT,
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    /*
      One mapping per center + role + sequence type: saving a combination that exists updates it.
      Returns Result, Id:  1 created, 2 updated, -1 not found, -2 another mapping has the combination,
      -3 unknown center / role, -4 the sequence does not exist or is not of that type
    */
    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @Existing INT = (SELECT mappingId FROM dbo.PrintSequenceMapping WITH (UPDLOCK, HOLDLOCK)
                                 WHERE centerId = @CenterId AND roleId = @RoleId AND sequenceType = @SequenceType);
        IF @MappingId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.PrintSequenceMapping WHERE mappingId = @MappingId)
            SET @Result = -1;
        ELSE IF (@CenterId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)) OR (@RoleId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.RoleMaster WHERE roleId = @RoleId))
            SET @Result = -3;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.SequenceMaster WHERE sequenceId = @SequenceId AND name = @SequenceType)
            SET @Result = -4;
        ELSE IF @MappingId <> 0 AND @Existing IS NOT NULL AND @Existing <> @MappingId
            SET @Result = -2;
        ELSE
        BEGIN
            IF @MappingId = 0 SET @MappingId = ISNULL(@Existing, 0);
            IF @MappingId = 0
            BEGIN
                INSERT INTO dbo.PrintSequenceMapping (centerId, roleId, sequenceType, sequenceId, createdBy)
                VALUES (@CenterId, @RoleId, @SequenceType, @SequenceId, @ModifiedBy);
                SET @MappingId = CAST(SCOPE_IDENTITY() AS INT);
                SET @Result = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.PrintSequenceMapping SET centerId = @CenterId, roleId = @RoleId, sequenceType = @SequenceType,
                    sequenceId = @SequenceId, lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
                WHERE mappingId = @MappingId;
                SET @Result = 2;
            END
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, @MappingId AS Id;
END
