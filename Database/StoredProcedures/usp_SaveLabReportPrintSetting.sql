CREATE OR ALTER PROCEDURE dbo.usp_SaveLabReportPrintSetting
    @CenterId INT, @SettingsJson NVARCHAR(MAX), @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    -- One row per center. Returns Result, Id:  1 created, 2 updated, -3 unknown center, -4 not a JSON object
    DECLARE @Result INT, @Id INT;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Id = settingId FROM dbo.LabReportPrintSettingMaster WITH (UPDLOCK, HOLDLOCK) WHERE centerId = @CenterId;
        IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF ISJSON(@SettingsJson) = 0 OR LEFT(LTRIM(@SettingsJson), 1) <> '{'
            SET @Result = -4;
        ELSE IF @Id IS NULL
        BEGIN
            INSERT INTO dbo.LabReportPrintSettingMaster (centerId, settingsJson, createdBy)
            VALUES (@CenterId, @SettingsJson, @ModifiedBy);
            SET @Id = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.LabReportPrintSettingMaster SET settingsJson = @SettingsJson,
                lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
            WHERE settingId = @Id;
            SET @Result = 2;
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, ISNULL(@Id, 0) AS Id;
END
