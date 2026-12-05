CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateSpecimenSiteMaster
    @SpecimenSiteId    INT           = 0,     -- 0 = create, > 0 = update
    @SiteName          NVARCHAR(100),
    @SiteCode          VARCHAR(10)   = NULL,  -- uppercase; NULL = none
    @SnomedCode        VARCHAR(18)   = NULL,  -- SNOMED CT concept id; NULL = none
    @FixativeId        INT           = NULL,  -- dbo.HistoOptionMaster 'fixative'; NULL = none
    @DefaultTemplateId INT           = NULL,  -- dbo.HistoReportTemplateMaster; NULL = none
    @IsActive          BIT           = 1,
    @ModifiedBy        VARCHAR(50)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, Id
        Result  1 = created, 2 = updated
        Result -1 = site not found (update case)
        Result -2 = siteName already used by another site
        Result -3 = fixativeId is not an active fixative (the one already saved on the site is allowed)
        Result -4 = defaultTemplateId is not an active template of this site or of any site
                    (the one already saved on the site is allowed while it still fits the site)
        Result -5 = siteCode already used by another site
        Result -6 = snomedCode already used by another site
      ipAddress is written by the table's audit trigger (migration 999).
    */
    DECLARE @Result INT, @SavedFixativeId INT, @SavedTemplateId INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @SpecimenSiteId <> 0
            SELECT @SavedFixativeId = fixativeId, @SavedTemplateId = defaultTemplateId
            FROM dbo.SpecimenSiteMaster WITH (UPDLOCK, HOLDLOCK) WHERE specimenSiteId = @SpecimenSiteId;

        IF @SpecimenSiteId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF @FixativeId IS NOT NULL
             AND NOT EXISTS (SELECT 1 FROM dbo.HistoOptionMaster
                             WHERE optionId = @FixativeId AND optionType = 'fixative'
                               AND (isActive = 1 OR optionId = @SavedFixativeId))
            SET @Result = -3;
        ELSE IF @DefaultTemplateId IS NOT NULL
             AND NOT EXISTS (SELECT 1 FROM dbo.HistoReportTemplateMaster
                             WHERE templateId = @DefaultTemplateId
                               AND (isActive = 1 OR templateId = @SavedTemplateId)
                               AND (specimenSiteId IS NULL OR specimenSiteId = @SpecimenSiteId))
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM dbo.SpecimenSiteMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE siteName = @SiteName AND specimenSiteId <> @SpecimenSiteId)
            SET @Result = -2;
        ELSE IF @SiteCode IS NOT NULL
             AND EXISTS (SELECT 1 FROM dbo.SpecimenSiteMaster WITH (UPDLOCK, HOLDLOCK)
                         WHERE siteCode = @SiteCode AND specimenSiteId <> @SpecimenSiteId)
            SET @Result = -5;
        ELSE IF @SnomedCode IS NOT NULL
             AND EXISTS (SELECT 1 FROM dbo.SpecimenSiteMaster WITH (UPDLOCK, HOLDLOCK)
                         WHERE snomedCode = @SnomedCode AND specimenSiteId <> @SpecimenSiteId)
            SET @Result = -6;
        ELSE IF @SpecimenSiteId = 0
        BEGIN
            INSERT INTO dbo.SpecimenSiteMaster
                (siteName, siteCode, snomedCode, fixativeId, defaultTemplateId, isActive, createdBy)
            VALUES (@SiteName, @SiteCode, @SnomedCode, @FixativeId, @DefaultTemplateId, @IsActive, @ModifiedBy);
            SET @SpecimenSiteId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.SpecimenSiteMaster SET
                siteName          = @SiteName,
                siteCode          = @SiteCode,
                snomedCode        = @SnomedCode,
                fixativeId        = @FixativeId,
                defaultTemplateId = @DefaultTemplateId,
                isActive          = @IsActive,
                lastModifiedBy    = @ModifiedBy,
                lastModifiedOn    = SYSDATETIME()
            WHERE specimenSiteId = @SpecimenSiteId;
            SET @Result = 2;
        END

        COMMIT;
        SELECT @Result AS Result, @SpecimenSiteId AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
