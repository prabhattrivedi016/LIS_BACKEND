CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateCenterMaster
    @CenterId          INT          = 0,      -- 0 = create, > 0 = update that center
    @CenterName        VARCHAR(250),
    @CenterCode        VARCHAR(10),
    @Email             VARCHAR(200) = NULL,
    @Contact           VARCHAR(15)  = NULL,
    @CenterType        INT          = NULL,
    @HomeCenterId      INT          = NULL,   -- collection center: its home center; NULL otherwise
    @ActiveInBranches  VARCHAR(200) = NULL,
    @Address           VARCHAR(250) = NULL,
    @Pincode           VARCHAR(10)  = NULL,
    @IsActive          BIT          = 1,
    @ModifiedBy        VARCHAR(50)  = NULL    -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, CenterId
        Result  1 = created   (CenterId = new id)
        Result  2 = updated
        Result -1 = center not found (update case)
        Result -2 = centerCode already used by another center
        Result -3 = homeCenterId is not another existing center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @CenterId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE centerId = @CenterId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.CenterMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerCode = @CenterCode AND centerId <> @CenterId)
        BEGIN
            SET @Result = -2;
        END
        ELSE IF @HomeCenterId IS NOT NULL
             AND (@HomeCenterId = @CenterId
                  OR NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @HomeCenterId))
        BEGIN
            SET @Result = -3;
        END
        ELSE IF @CenterId = 0
        BEGIN
            INSERT INTO dbo.CenterMaster
                (centerName, centerCode, email, contact, centerType, homeCenterId,
                 activeInBranches, address, pincode, isActive, createdBy)
            VALUES
                (@CenterName, @CenterCode, @Email, @Contact, @CenterType, @HomeCenterId,
                 @ActiveInBranches, @Address, @Pincode, @IsActive, @ModifiedBy);

            SET @CenterId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.CenterMaster SET
                centerName       = @CenterName,
                centerCode       = @CenterCode,
                email            = @Email,
                contact          = @Contact,
                centerType       = @CenterType,
                homeCenterId     = @HomeCenterId,
                activeInBranches = @ActiveInBranches,
                address          = @Address,
                pincode          = @Pincode,
                isActive         = @IsActive,
                lastModifiedBy   = @ModifiedBy,
                updatedOn        = SYSDATETIME()
            WHERE centerId = @CenterId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @CenterId AS CenterId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
