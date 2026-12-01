CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateRateListMaster
    @RateListId   INT          = 0,      -- 0 = create, > 0 = update that rate list
    @RateListName VARCHAR(100),
    @CenterId     INT,                   -- dbo.CenterMaster.centerId the rate list belongs to
    @IsActive     BIT          = 1,
    @ModifiedBy   VARCHAR(50)  = NULL    -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, RateListId
        Result  1 = created   (RateListId = new id)
        Result  2 = updated
        Result -1 = rate list not found (update case)
        Result -2 = rateListName already used by another rate list of the same center
        Result -3 = centerId is not an existing center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @RateListId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.RateListMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE rateListId = @RateListId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
        BEGIN
            SET @Result = -3;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.RateListMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND rateListName = @RateListName
                          AND rateListId <> @RateListId)
        BEGIN
            SET @Result = -2;
        END
        ELSE IF @RateListId = 0
        BEGIN
            INSERT INTO dbo.RateListMaster (rateListName, centerId, isActive, createdBy)
            VALUES (@RateListName, @CenterId, @IsActive, @ModifiedBy);

            SET @RateListId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.RateListMaster SET
                rateListName = @RateListName,
                centerId     = @CenterId,
                isActive     = @IsActive,
                modifiedBy   = @ModifiedBy,
                modifiedOn   = SYSDATETIME()
            WHERE rateListId = @RateListId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @RateListId AS RateListId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
