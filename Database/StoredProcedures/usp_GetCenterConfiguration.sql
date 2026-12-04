CREATE OR ALTER PROCEDURE dbo.usp_GetCenterConfiguration
    @CenterId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. the center's configuration (no row = nothing saved yet)
    SELECT configurationId, centerId, gstin, maxDiscountPercent,
           CAST(isRoundOffBills AS INT) AS isRoundOffBills,
           CAST(isAllowBackDateBooking AS INT) AS isAllowBackDateBooking,
           CAST(isAllowHomeCollection AS INT) AS isAllowHomeCollection,
           CAST(isWhatsappAllow AS INT) AS isWhatsappAllow,
           CAST(isAutoSendReport AS INT) AS isAutoSendReport,
           CAST(isCriticalValueAlert AS INT) AS isCriticalValueAlert,
           alertMobile,
           CAST(isPrintLetterhead AS INT) AS isPrintLetterhead,
           CAST(isPrintNablLogo AS INT) AS isPrintNablLogo,
           CAST(isPrintDoctorSignature AS INT) AS isPrintDoctorSignature,
           CAST(isPrintQrCode AS INT) AS isPrintQrCode,
           reportWatermark, reportFooterNote,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.CenterConfigurationMaster
    WHERE centerId = @CenterId;

    -- 2. its working hours, Monday first ("HH:mm")
    SELECT dayOfWeek, CAST(isOpen AS INT) AS isOpen,
           CONVERT(VARCHAR(5), openTime, 108) AS openTime,
           CONVERT(VARCHAR(5), closeTime, 108) AS closeTime
    FROM dbo.CenterWorkingHourMaster
    WHERE centerId = @CenterId
    ORDER BY dayOfWeek;
END
