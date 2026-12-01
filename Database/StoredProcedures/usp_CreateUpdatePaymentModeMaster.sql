CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdatePaymentModeMaster
    @PaymentModeId     INT          = 0,      -- 0 = create, > 0 = update that payment mode
    @CenterId          INT,                   -- dbo.CenterMaster.centerId the payment mode belongs to
    @PaymentModeName   VARCHAR(100),
    @PaymentModeTypeId INT,                   -- dbo.PickListMaster.id where name = 'payModeType'
    @IsRefundAllowed   BIT          = 0,
    @IsActive          BIT          = 1,
    @ModifiedBy        VARCHAR(50)  = NULL    -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, PaymentModeId
        Result  1 = created   (PaymentModeId = new id)
        Result  2 = updated
        Result -1 = payment mode not found (update case)
        Result -2 = paymentModeName already used by another payment mode of the same center
        Result -3 = centerId is not an existing center
        Result -4 = paymentModeTypeId is not a payModeType pick list id
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @PaymentModeId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.PaymentModeMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE paymentModeId = @PaymentModeId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
        BEGIN
            SET @Result = -3;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster
                            WHERE id = @PaymentModeTypeId AND name = 'payModeType')
        BEGIN
            SET @Result = -4;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.PaymentModeMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND paymentModeName = @PaymentModeName
                          AND paymentModeId <> @PaymentModeId)
        BEGIN
            SET @Result = -2;
        END
        ELSE IF @PaymentModeId = 0
        BEGIN
            INSERT INTO dbo.PaymentModeMaster
                (centerId, paymentModeName, paymentModeTypeId, isRefundAllowed, isActive, createdBy)
            VALUES
                (@CenterId, @PaymentModeName, @PaymentModeTypeId, @IsRefundAllowed, @IsActive, @ModifiedBy);

            SET @PaymentModeId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.PaymentModeMaster SET
                centerId          = @CenterId,
                paymentModeName   = @PaymentModeName,
                paymentModeTypeId = @PaymentModeTypeId,
                isRefundAllowed   = @IsRefundAllowed,
                isActive          = @IsActive,
                lastModifiedBy    = @ModifiedBy,
                lastModifiedOn    = SYSDATETIME()
            WHERE paymentModeId = @PaymentModeId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @PaymentModeId AS PaymentModeId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
