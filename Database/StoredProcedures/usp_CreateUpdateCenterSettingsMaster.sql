CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateCenterSettingsMaster
    @CenterId            INT,                      -- the center; its row is created or updated
    @RateTypeId          INT,                      -- dbo.PanelMaster.panelId (active, of / active in the center)
    @OwnerName           VARCHAR(100),
    @PanNo               VARCHAR(10)    = NULL,
    @IsPanVerified       BIT            = 0,
    @SalesExecutiveId    INT            = NULL,    -- dbo.SalesMaster.salesId of the center (NULL = none)
    @SettlementTypeId    INT,                      -- dbo.PickListMaster id of 'settlementType'
    @SecurityAmt         DECIMAL(18, 2) = 0,
    @CreditLimit         DECIMAL(18, 2) = 0,
    @LowBalanceAlert     DECIMAL(18, 2) = 0,
    @DealDocument        VARCHAR(MAX)   = NULL,    -- base64 data URL; NULL = keep the saved one, '' = remove it
    @DealDocumentName    VARCHAR(255)   = NULL,
    @UhidSequenceId      INT,                      -- dbo.SequenceMaster ids of the center, by type
    @BillSequenceId      INT,
    @ReceiptSequenceId   INT,
    @IsPrePrintedBarcode BIT            = 0,
    @IsDueReport         BIT            = 0,
    @IsReportLock        BIT            = 0,
    @IsBookingLock       BIT            = 0,
    @IsSmsAllow          BIT            = 0,
    @IsEmailAllow        BIT            = 0,
    @ModifiedBy          VARCHAR(50)    = NULL     -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, CenterSettingId
        Result  1 = created (the center had no settings yet)
        Result  2 = updated
        Result -3 = centerId is not an existing center
        Result -4 = rateTypeId is not an active panel of the center (owned or in activeInCenters)
        Result -5 = salesExecutiveId is not a sales person of the center
        Result -6 = settlementTypeId is not a settlementType pick list value
        Result -7 = uhidSequenceId is not a UHID sequence of the center
        Result -8 = billSequenceId is not a Bill sequence of the center
        Result -9 = receiptSequenceId is not a Receipt sequence of the center
    */
    DECLARE @Result INT, @CenterSettingId INT;

    -- names copied next to the ids (NULL when the id is not valid for the center)
    DECLARE @RateType VARCHAR(100) =
        (SELECT panelName FROM dbo.PanelMaster
         WHERE panelId = @RateTypeId AND isActive = 1
           AND (centerId = @CenterId
                OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(activeInCenters, ''), ',') c
                           WHERE TRY_CAST(c.value AS INT) = @CenterId)));
    DECLARE @SalesName VARCHAR(100) =
        (SELECT salesName FROM dbo.SalesMaster
         WHERE salesId = @SalesExecutiveId AND centerId = @CenterId);
    DECLARE @UhidSequence VARCHAR(50) =
        (SELECT ISNULL(preview, '') FROM dbo.SequenceMaster
         WHERE sequenceId = @UhidSequenceId AND centerId = @CenterId AND name = 'UHID');
    DECLARE @BillSequence VARCHAR(50) =
        (SELECT ISNULL(preview, '') FROM dbo.SequenceMaster
         WHERE sequenceId = @BillSequenceId AND centerId = @CenterId AND name = 'Bill');
    DECLARE @ReceiptSequence VARCHAR(50) =
        (SELECT ISNULL(preview, '') FROM dbo.SequenceMaster
         WHERE sequenceId = @ReceiptSequenceId AND centerId = @CenterId AND name = 'Receipt');

    BEGIN TRY
        BEGIN TRAN;

        SELECT @CenterSettingId = centerSettingId
        FROM dbo.CenterSettingsMaster WITH (UPDLOCK, HOLDLOCK)
        WHERE centerId = @CenterId;

        IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF @RateType IS NULL
            SET @Result = -4;
        ELSE IF @SalesExecutiveId IS NOT NULL AND @SalesName IS NULL
            SET @Result = -5;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster
                            WHERE id = @SettlementTypeId AND name = 'settlementType')
            SET @Result = -6;
        ELSE IF @UhidSequence IS NULL
            SET @Result = -7;
        ELSE IF @BillSequence IS NULL
            SET @Result = -8;
        ELSE IF @ReceiptSequence IS NULL
            SET @Result = -9;
        ELSE IF @CenterSettingId IS NULL
        BEGIN
            INSERT INTO dbo.CenterSettingsMaster
                (centerId, rateTypeId, rateType, ownerName, panNo, isPanVerified,
                 salesExecutiveId, salesName, settlementTypeId,
                 securityAmt, creditLimit, lowBalanceAlert,
                 dealDocument, dealDocumentName,
                 uhidSequenceId, uhidSequence, billSequenceId, billSequence,
                 receiptSequenceId, receiptSequence,
                 isPrePrintedBarcode, isDueReport, isReportLock, isBookingLock,
                 isSmsAllow, isEmailAllow, createdBy)
            VALUES
                (@CenterId, @RateTypeId, @RateType, @OwnerName, NULLIF(@PanNo, ''), @IsPanVerified,
                 @SalesExecutiveId, @SalesName, @SettlementTypeId,
                 @SecurityAmt, @CreditLimit, @LowBalanceAlert,
                 NULLIF(@DealDocument, ''),
                 CASE WHEN NULLIF(@DealDocument, '') IS NULL THEN NULL ELSE @DealDocumentName END,
                 @UhidSequenceId, @UhidSequence, @BillSequenceId, @BillSequence,
                 @ReceiptSequenceId, @ReceiptSequence,
                 @IsPrePrintedBarcode, @IsDueReport, @IsReportLock, @IsBookingLock,
                 @IsSmsAllow, @IsEmailAllow, @ModifiedBy);

            SET @CenterSettingId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.CenterSettingsMaster SET
                rateTypeId          = @RateTypeId,
                rateType            = @RateType,
                ownerName           = @OwnerName,
                panNo               = NULLIF(@PanNo, ''),
                isPanVerified       = @IsPanVerified,
                salesExecutiveId    = @SalesExecutiveId,
                salesName           = @SalesName,
                settlementTypeId    = @SettlementTypeId,
                securityAmt         = @SecurityAmt,
                creditLimit         = @CreditLimit,
                lowBalanceAlert     = @LowBalanceAlert,
                -- NULL keeps the saved document, '' removes it, anything else replaces it
                dealDocument        = CASE WHEN @DealDocument IS NULL THEN dealDocument
                                           ELSE NULLIF(@DealDocument, '') END,
                dealDocumentName    = CASE WHEN @DealDocument IS NULL THEN dealDocumentName
                                           WHEN @DealDocument = '' THEN NULL
                                           ELSE @DealDocumentName END,
                uhidSequenceId      = @UhidSequenceId,
                uhidSequence        = @UhidSequence,
                billSequenceId      = @BillSequenceId,
                billSequence        = @BillSequence,
                receiptSequenceId   = @ReceiptSequenceId,
                receiptSequence     = @ReceiptSequence,
                isPrePrintedBarcode = @IsPrePrintedBarcode,
                isDueReport         = @IsDueReport,
                isReportLock        = @IsReportLock,
                isBookingLock       = @IsBookingLock,
                isSmsAllow          = @IsSmsAllow,
                isEmailAllow        = @IsEmailAllow,
                modifiedBy          = @ModifiedBy,
                modifiedOn          = SYSDATETIME()
            WHERE centerSettingId = @CenterSettingId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, ISNULL(@CenterSettingId, 0) AS CenterSettingId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
