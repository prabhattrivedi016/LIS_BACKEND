CREATE OR ALTER PROCEDURE dbo.usp_GetCenterSettingsMaster
    @CenterSettingId INT = NULL,
    @CenterId        INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- one row per center; settlementTypeName = the settlementType pick list text
    SELECT
        s.centerSettingId, s.centerId, s.rateTypeId, s.rateType, s.ownerName,
        s.panNo, s.isPanVerified, s.salesExecutiveId, s.salesName,
        s.settlementTypeId, p.value AS settlementTypeName,
        s.securityAmt, s.creditLimit, s.lowBalanceAlert,
        s.dealDocument, s.dealDocumentName,
        s.uhidSequenceId, s.uhidSequence, s.billSequenceId, s.billSequence,
        s.receiptSequenceId, s.receiptSequence,
        s.isPrePrintedBarcode, s.isDueReport, s.isReportLock, s.isBookingLock,
        s.isSmsAllow, s.isEmailAllow,
        s.createdBy, s.createdOn, s.modifiedBy, s.modifiedOn, s.uniqueId
    FROM dbo.CenterSettingsMaster s
    LEFT JOIN dbo.PickListMaster p
        ON p.id = s.settlementTypeId AND p.name = 'settlementType'
    WHERE (@CenterSettingId IS NULL OR s.centerSettingId = @CenterSettingId)
      AND (@CenterId IS NULL OR s.centerId = @CenterId)
    ORDER BY s.centerId
    OPTION (RECOMPILE);
END
