CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateDepartmentOptionMaster
    @OptionId   INT          = 0,     -- 0 = create, > 0 = update (rename) that option
    @OptionType VARCHAR(20),          -- 'reportFormat' / 'head' (kept on update)
    @OptionName VARCHAR(100),
    @IsActive   BIT          = 1,
    @ModifiedBy VARCHAR(50)  = NULL   -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, OptionId
        Result  1 = created   (OptionId = new id)
        Result  2 = updated
        Result -1 = option not found (update case)
        Result -2 = optionName already used by another option of the same type
        Result -3 = optionType is not 'reportFormat' or 'head'
      A rename is copied to the departments that use the option.
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the option keeps its own type
        IF @OptionId <> 0
            SELECT @OptionType = optionType FROM dbo.DepartmentOptionMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE optionId = @OptionId;

        IF @OptionId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF @OptionType NOT IN ('reportFormat', 'head')
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DepartmentOptionMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE optionType = @OptionType AND optionName = @OptionName
                          AND optionId <> @OptionId)
            SET @Result = -2;
        ELSE IF @OptionId = 0
        BEGIN
            INSERT INTO dbo.DepartmentOptionMaster (optionType, optionName, isActive, createdBy)
            VALUES (@OptionType, @OptionName, @IsActive, @ModifiedBy);

            SET @OptionId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.DepartmentOptionMaster SET
                optionName = @OptionName,
                isActive   = @IsActive,
                modifiedBy = @ModifiedBy,
                modifiedOn = SYSDATETIME()
            WHERE optionId = @OptionId;

            -- departments keep a copy of the name
            UPDATE dbo.DepartmentMaster SET reportFormat = @OptionName WHERE reportFormatId = @OptionId;
            UPDATE dbo.DepartmentMaster SET head = @OptionName WHERE headId = @OptionId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @OptionId AS OptionId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
