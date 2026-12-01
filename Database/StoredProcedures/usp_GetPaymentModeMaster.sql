CREATE OR ALTER PROCEDURE dbo.usp_GetPaymentModeMaster
    @PaymentModeId INT = NULL,
    @CenterId      INT = NULL,
    @IsActive      BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- paymentModeTypeName = text of the payModeType pick list value (Cash, Credit, ...)
    SELECT
        pm.paymentModeId, pm.centerId, pm.paymentModeName,
        pm.paymentModeTypeId, pl.value AS paymentModeTypeName,
        pm.isRefundAllowed, pm.isActive,
        pm.createdBy, pm.createdOn, pm.lastModifiedBy, pm.lastModifiedOn, pm.uniqueId
    FROM dbo.PaymentModeMaster pm
    LEFT JOIN dbo.PickListMaster pl
        ON pl.id = pm.paymentModeTypeId AND pl.name = 'payModeType'
    WHERE (@PaymentModeId IS NULL OR pm.paymentModeId = @PaymentModeId)
      AND (@CenterId IS NULL OR pm.centerId = @CenterId)
      AND (@IsActive IS NULL OR pm.isActive = @IsActive)
    ORDER BY pm.paymentModeName
    OPTION (RECOMPILE);
END
