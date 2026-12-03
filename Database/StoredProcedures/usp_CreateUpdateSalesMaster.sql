CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateSalesMaster
    @SalesId          INT          = 0,     -- 0 = create, > 0 = update that sales person
    @CenterId         INT,                  -- dbo.CenterMaster.centerId the sales person belongs to
    @SalesCode        VARCHAR(20),
    @SalesName        VARCHAR(100),
    @Mobile           VARCHAR(10)  = '',
    @Email            VARCHAR(100) = '',
    @IsMobileVerified BIT          = 0,
    @IsEmailVerified  BIT          = 0,
    @IsActive         BIT          = 1,
    @ModifiedBy       VARCHAR(50)  = NULL,  -- logged-in userName (createdBy / modifiedBy)
    @IpAddress        VARCHAR(45)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SalesId
        Result  1 = created   (SalesId = new id)
        Result  2 = updated
        Result -1 = sales person not found (update case)
        Result -2 = salesCode already used by another sales person of the same center
        Result -3 = centerId is not an existing center
    */
    DECLARE @Result INT;
    SET @Mobile = ISNULL(@Mobile, '');
    SET @Email  = ISNULL(@Email, '');
    -- an empty value can't be verified
    IF @Mobile = '' SET @IsMobileVerified = 0;
    IF @Email  = '' SET @IsEmailVerified  = 0;

    BEGIN TRY
        BEGIN TRAN;

        IF @SalesId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.SalesMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE salesId = @SalesId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
        BEGIN
            SET @Result = -3;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.SalesMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND salesCode = @SalesCode
                          AND salesId <> @SalesId)
        BEGIN
            SET @Result = -2;
        END
        ELSE IF @SalesId = 0
        BEGIN
            INSERT INTO dbo.SalesMaster
                (centerId, salesCode, salesName, mobile, email,
                 isMobileVerified, isEmailVerified, isActive, createdBy, ipAddress)
            VALUES
                (@CenterId, @SalesCode, @SalesName, @Mobile, @Email,
                 @IsMobileVerified, @IsEmailVerified, @IsActive, @ModifiedBy, @IpAddress);

            SET @SalesId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.SalesMaster SET
                centerId         = @CenterId,
                salesCode        = @SalesCode,
                salesName        = @SalesName,
                mobile           = @Mobile,
                email            = @Email,
                isMobileVerified = @IsMobileVerified,
                isEmailVerified  = @IsEmailVerified,
                isActive         = @IsActive,
                modifiedBy       = @ModifiedBy,
                modifiedOn       = SYSDATETIME(),
                ipAddress        = @IpAddress
            WHERE salesId = @SalesId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @SalesId AS SalesId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
