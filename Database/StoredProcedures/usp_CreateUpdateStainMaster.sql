CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateStainMaster
    @StainId     INT            = 0,     -- 0 = create, > 0 = update
    @StainName   NVARCHAR(100),
    @StainCode   VARCHAR(10)    = NULL,  -- uppercase; NULL = none
    @StainTypeId INT            = NULL,  -- dbo.HistoOptionMaster 'stainType'; NULL = none
    @Charge      DECIMAL(10, 2) = 0,     -- rupees, 0 = no separate charge
    @IsActive    BIT            = 1,
    @ModifiedBy  VARCHAR(50)    = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, Id
        Result  1 = created, 2 = updated
        Result -1 = stain not found (update case)
        Result -2 = stainName already used by another stain
        Result -3 = stainTypeId is not an active stain type (the type already saved on the stain is allowed)
        Result -5 = stainCode already used by another stain
      ipAddress is written by the table's audit trigger (migration 999).
    */
    DECLARE @Result INT, @SavedTypeId INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @StainId <> 0
            SELECT @SavedTypeId = stainTypeId FROM dbo.StainMaster WITH (UPDLOCK, HOLDLOCK) WHERE stainId = @StainId;

        IF @StainId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF @StainTypeId IS NOT NULL
             AND NOT EXISTS (SELECT 1 FROM dbo.HistoOptionMaster
                             WHERE optionId = @StainTypeId AND optionType = 'stainType'
                               AND (isActive = 1 OR optionId = @SavedTypeId))
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.StainMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE stainName = @StainName AND stainId <> @StainId)
            SET @Result = -2;
        ELSE IF @StainCode IS NOT NULL
             AND EXISTS (SELECT 1 FROM dbo.StainMaster WITH (UPDLOCK, HOLDLOCK)
                         WHERE stainCode = @StainCode AND stainId <> @StainId)
            SET @Result = -5;
        ELSE IF @StainId = 0
        BEGIN
            INSERT INTO dbo.StainMaster (stainName, stainCode, stainTypeId, charge, isActive, createdBy)
            VALUES (@StainName, @StainCode, @StainTypeId, @Charge, @IsActive, @ModifiedBy);
            SET @StainId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.StainMaster SET
                stainName      = @StainName,
                stainCode      = @StainCode,
                stainTypeId    = @StainTypeId,
                charge         = @Charge,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE stainId = @StainId;
            SET @Result = 2;
        END

        COMMIT;
        SELECT @Result AS Result, @StainId AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
