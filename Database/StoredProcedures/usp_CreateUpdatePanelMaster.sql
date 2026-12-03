CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdatePanelMaster
    @PanelId             INT           = 0,     -- 0 = create, > 0 = update that panel
    @CenterId            INT,                   -- dbo.CenterMaster.centerId the panel belongs to
    @PanelName           VARCHAR(100),
    @PanelCode           VARCHAR(20),
    @RateListId          INT,                   -- dbo.RateListMaster.rateListId (active, same center)
    @AllowedPaymentModes VARCHAR(500)  = NULL,  -- dbo.PaymentModeMaster ids, e.g. '1,2,3'
    @ActiveInCenters     VARCHAR(1000) = NULL,  -- dbo.CenterMaster ids, e.g. '1,2'
    @IsActive            BIT           = 1,
    @ModifiedBy          VARCHAR(50)   = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, PanelId
        Result  1 = created   (PanelId = new id)
        Result  2 = updated
        Result -1 = panel not found (update case)
        Result -2 = panelName already used by another panel of the same center
        Result -3 = centerId is not an existing center
        Result -4 = panelCode already used by another panel of the same center
        Result -5 = rateListId is not an active rate list of @CenterId (the panel's branch)
        Result -6 = allowedPaymentModes has a payment mode id that does not exist
        Result -7 = activeInCenters has a center id that does not exist
    */
    DECLARE @Result INT;
    DECLARE @RateListName VARCHAR(100) =
        (SELECT rateListName FROM dbo.RateListMaster
         WHERE rateListId = @RateListId AND centerId = @CenterId AND isActive = 1);

    BEGIN TRY
        BEGIN TRAN;

        IF @PanelId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.PanelMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE panelId = @PanelId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
        BEGIN
            SET @Result = -3;
        END
        ELSE IF @RateListName IS NULL
        BEGIN
            SET @Result = -5;
        END
        ELSE IF EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(@AllowedPaymentModes, ''), ',') s
                        WHERE LTRIM(RTRIM(s.value)) <> ''
                          AND NOT EXISTS (SELECT 1 FROM dbo.PaymentModeMaster p
                                          WHERE p.paymentModeId = TRY_CAST(s.value AS INT)))
        BEGIN
            SET @Result = -6;
        END
        ELSE IF EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(@ActiveInCenters, ''), ',') s
                        WHERE LTRIM(RTRIM(s.value)) <> ''
                          AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster c
                                          WHERE c.centerId = TRY_CAST(s.value AS INT)))
        BEGIN
            SET @Result = -7;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.PanelMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND panelName = @PanelName
                          AND panelId <> @PanelId)
        BEGIN
            SET @Result = -2;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.PanelMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND panelCode = @PanelCode
                          AND panelId <> @PanelId)
        BEGIN
            SET @Result = -4;
        END
        ELSE IF @PanelId = 0
        BEGIN
            INSERT INTO dbo.PanelMaster
                (centerId, panelName, panelCode, rateListId, rateListName,
                 allowedPaymentModes, activeInCenters, isActive, createdBy)
            VALUES
                (@CenterId, @PanelName, @PanelCode, @RateListId, @RateListName,
                 @AllowedPaymentModes, @ActiveInCenters, @IsActive, @ModifiedBy);

            SET @PanelId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.PanelMaster SET
                centerId            = @CenterId,
                panelName           = @PanelName,
                panelCode           = @PanelCode,
                rateListId          = @RateListId,
                rateListName        = @RateListName,
                allowedPaymentModes = @AllowedPaymentModes,
                activeInCenters     = @ActiveInCenters,
                isActive            = @IsActive,
                lastModifiedBy      = @ModifiedBy,
                lastModifiedOn      = SYSDATETIME()
            WHERE panelId = @PanelId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @PanelId AS PanelId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
