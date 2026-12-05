CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateHistoOptionMaster
    @OptionId   INT           = 0,     -- 0 = create, > 0 = update (keeps its type)
    @OptionType VARCHAR(20),           -- 'fixative' | 'stainType'
    @OptionName NVARCHAR(100),
    @IsActive   BIT           = 1,
    @ModifiedBy VARCHAR(50)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, Id
        Result  1 = created, 2 = updated
        Result -1 = option not found (update case)
        Result -2 = optionName already used by another option of the same type
        Result -3 = optionType is not fixative or stainType
      ipAddress is written by the table's audit trigger (migration 999).
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the option keeps its own type
        IF @OptionId <> 0
            SELECT @OptionType = optionType FROM dbo.HistoOptionMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE optionId = @OptionId;

        IF @OptionId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF @OptionType NOT IN ('fixative', 'stainType')
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.HistoOptionMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE optionType = @OptionType AND optionName = @OptionName AND optionId <> @OptionId)
            SET @Result = -2;
        ELSE IF @OptionId = 0
        BEGIN
            INSERT INTO dbo.HistoOptionMaster (optionType, optionName, isActive, createdBy)
            VALUES (@OptionType, @OptionName, @IsActive, @ModifiedBy);
            SET @OptionId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.HistoOptionMaster SET
                optionName     = @OptionName,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE optionId = @OptionId;
            SET @Result = 2;
        END

        COMMIT;
        SELECT @Result AS Result, @OptionId AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
