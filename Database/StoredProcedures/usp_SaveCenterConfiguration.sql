CREATE OR ALTER PROCEDURE dbo.usp_SaveCenterConfiguration
    @CenterId               INT,
    @Gstin                  VARCHAR(15)   = NULL,
    @MaxDiscountPercent     DECIMAL(5, 2) = 0,
    @IsRoundOffBills        BIT = 0,
    @IsAllowBackDateBooking BIT = 0,
    @IsAllowHomeCollection  BIT = 0,
    @IsWhatsappAllow        BIT = 0,
    @IsAutoSendReport       BIT = 0,
    @IsCriticalValueAlert   BIT = 0,
    @AlertMobile            VARCHAR(10)   = NULL,
    @IsPrintLetterhead      BIT = 0,
    @IsPrintNablLogo        BIT = 0,
    @IsPrintDoctorSignature BIT = 0,
    @IsPrintQrCode          BIT = 0,
    @ReportWatermark        VARCHAR(40)   = NULL,
    @ReportFooterNote       VARCHAR(500)  = NULL,
    @WorkingHoursJson       NVARCHAR(MAX) = NULL,  -- [{"dayOfWeek":1,"isOpen":1,"openTime":"08:00","closeTime":"20:00"}, ...]
    @ModifiedBy             VARCHAR(50)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Creates or updates the center's configuration and replaces its working hours (one row per day given).
      Returns one row: Result
        Result  1 = created, 2 = updated
        Result -1 = the center does not exist
        Result -2 = working hours are not valid (day not 1-7, repeated, or an open day closing before it opens)
    */
    IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
    BEGIN
        SELECT -1 AS Result;
        RETURN;
    END

    DECLARE @Hours TABLE (dayOfWeek INT, isOpen BIT, openTime TIME(0), closeTime TIME(0));
    IF ISJSON(@WorkingHoursJson) = 1
        INSERT INTO @Hours (dayOfWeek, isOpen, openTime, closeTime)
        SELECT dayOfWeek, isOpen, TRY_CAST(NULLIF(openTime, '') AS TIME(0)), TRY_CAST(NULLIF(closeTime, '') AS TIME(0))
        FROM OPENJSON(@WorkingHoursJson)
             WITH (dayOfWeek INT, isOpen BIT, openTime VARCHAR(5), closeTime VARCHAR(5));

    IF EXISTS (SELECT 1 FROM @Hours WHERE dayOfWeek NOT BETWEEN 1 AND 7 OR dayOfWeek IS NULL)
       OR EXISTS (SELECT dayOfWeek FROM @Hours GROUP BY dayOfWeek HAVING COUNT(*) > 1)
       OR EXISTS (SELECT 1 FROM @Hours WHERE isOpen = 1
                  AND (openTime IS NULL OR closeTime IS NULL OR closeTime <= openTime))
    BEGIN
        SELECT -2 AS Result;
        RETURN;
    END

    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;

        IF EXISTS (SELECT 1 FROM dbo.CenterConfigurationMaster WITH (UPDLOCK, HOLDLOCK) WHERE centerId = @CenterId)
        BEGIN
            UPDATE dbo.CenterConfigurationMaster SET
                gstin = @Gstin, maxDiscountPercent = @MaxDiscountPercent, isRoundOffBills = @IsRoundOffBills,
                isAllowBackDateBooking = @IsAllowBackDateBooking, isAllowHomeCollection = @IsAllowHomeCollection,
                isWhatsappAllow = @IsWhatsappAllow, isAutoSendReport = @IsAutoSendReport,
                isCriticalValueAlert = @IsCriticalValueAlert, alertMobile = @AlertMobile,
                isPrintLetterhead = @IsPrintLetterhead, isPrintNablLogo = @IsPrintNablLogo,
                isPrintDoctorSignature = @IsPrintDoctorSignature, isPrintQrCode = @IsPrintQrCode,
                reportWatermark = @ReportWatermark, reportFooterNote = @ReportFooterNote,
                lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
            WHERE centerId = @CenterId;
            SET @Result = 2;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.CenterConfigurationMaster
                (centerId, gstin, maxDiscountPercent, isRoundOffBills, isAllowBackDateBooking, isAllowHomeCollection,
                 isWhatsappAllow, isAutoSendReport, isCriticalValueAlert, alertMobile,
                 isPrintLetterhead, isPrintNablLogo, isPrintDoctorSignature, isPrintQrCode,
                 reportWatermark, reportFooterNote, createdBy)
            VALUES
                (@CenterId, @Gstin, @MaxDiscountPercent, @IsRoundOffBills, @IsAllowBackDateBooking, @IsAllowHomeCollection,
                 @IsWhatsappAllow, @IsAutoSendReport, @IsCriticalValueAlert, @AlertMobile,
                 @IsPrintLetterhead, @IsPrintNablLogo, @IsPrintDoctorSignature, @IsPrintQrCode,
                 @ReportWatermark, @ReportFooterNote, @ModifiedBy);
            SET @Result = 1;
        END

        -- working hours: update the days that exist, add the others
        UPDATE w SET isOpen = h.isOpen, openTime = h.openTime, closeTime = h.closeTime,
                     lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
        FROM dbo.CenterWorkingHourMaster w
        JOIN @Hours h ON h.dayOfWeek = w.dayOfWeek
        WHERE w.centerId = @CenterId;

        INSERT INTO dbo.CenterWorkingHourMaster (centerId, dayOfWeek, isOpen, openTime, closeTime, createdBy)
        SELECT @CenterId, h.dayOfWeek, h.isOpen, h.openTime, h.closeTime, @ModifiedBy
        FROM @Hours h
        WHERE NOT EXISTS (SELECT 1 FROM dbo.CenterWorkingHourMaster w
                          WHERE w.centerId = @CenterId AND w.dayOfWeek = h.dayOfWeek);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH

    SELECT @Result AS Result;
END
