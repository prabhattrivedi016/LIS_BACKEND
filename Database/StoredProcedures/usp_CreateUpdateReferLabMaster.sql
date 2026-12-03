CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateReferLabMaster
    @ReferLabId    INT          = 0,     -- 0 = create, > 0 = update that refer lab
    @CenterId      INT,                  -- the center it belongs to (kept on update)
    @ReferLabName  VARCHAR(150),
    @ContactPerson VARCHAR(100) = NULL,
    @ContactNumber VARCHAR(10)  = NULL,
    @Address       VARCHAR(250) = NULL,
    @IsActive      BIT          = 1,
    @ModifiedBy    VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, ReferLabId
        Result  1 = created   (ReferLabId = new id)
        Result  2 = updated
        Result -1 = refer lab not found (update case)
        Result -2 = referLabName already used by another refer lab of the same center
        Result -3 = centerId is not an existing center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the refer lab keeps its own center
        IF @ReferLabId <> 0
            SELECT @CenterId = centerId FROM dbo.ReferLabMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE referLabId = @ReferLabId;

        IF @ReferLabId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.ReferLabMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND referLabName = @ReferLabName
                          AND referLabId <> @ReferLabId)
            SET @Result = -2;
        ELSE IF @ReferLabId = 0
        BEGIN
            INSERT INTO dbo.ReferLabMaster
                (centerId, referLabName, contactPerson, contactNumber, address, isActive, createdBy)
            VALUES
                (@CenterId, @ReferLabName, @ContactPerson, @ContactNumber, @Address, @IsActive, @ModifiedBy);

            SET @ReferLabId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.ReferLabMaster SET
                referLabName   = @ReferLabName,
                contactPerson  = @ContactPerson,
                contactNumber  = @ContactNumber,
                address        = @Address,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE referLabId = @ReferLabId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @ReferLabId AS ReferLabId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
