CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateHistoReportTemplate
    @TemplateId           INT           = 0,     -- 0 = create, > 0 = update
    @TemplateName         NVARCHAR(100),
    @SpecimenSiteId       INT           = NULL,  -- NULL = any site
    @GrossTemplate        NVARCHAR(MAX) = NULL,  -- HTML
    @MicroscopyTemplate   NVARCHAR(MAX) = NULL,  -- HTML
    @DiagnosisTemplate    NVARCHAR(MAX) = NULL,  -- HTML
    @HasSynopticChecklist BIT           = 0,
    @StainIds             VARCHAR(MAX)  = NULL,  -- default stains in order, "1,4,2"; NULL / '' = none
    @IsActive             BIT           = 1,
    @ModifiedBy           VARCHAR(50)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, Id
        Result  1 = created, 2 = updated
        Result -1 = template not found (update case)
        Result -2 = templateName already used by another template
        Result -3 = specimenSiteId is not an active site (the one already saved on the template is allowed)
        Result -4 = stainIds has an id that is not an active stain (stains already mapped are allowed)
      The stain mapping is replaced. Moving the template to another site clears it as the default
      template of the sites it no longer fits. ipAddress is written by the audit triggers (migration 999).
    */
    DECLARE @Result INT, @SavedSiteId INT;
    DECLARE @Stains TABLE (stainId INT PRIMARY KEY, sequenceNo INT NOT NULL);

    BEGIN TRY
        -- first position of each id (duplicates dropped); a non-number makes TRY_CAST NULL -> -4
        INSERT INTO @Stains (stainId, sequenceNo)
        SELECT stainId, MIN(ordinal)
        FROM (SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS stainId, CAST(ordinal AS INT) AS ordinal
              FROM STRING_SPLIT(ISNULL(@StainIds, ''), ',', 1)
              WHERE LTRIM(RTRIM(value)) <> '') x
        WHERE stainId IS NOT NULL
        GROUP BY stainId;

        BEGIN TRAN;

        IF @TemplateId <> 0
            SELECT @SavedSiteId = specimenSiteId
            FROM dbo.HistoReportTemplateMaster WITH (UPDLOCK, HOLDLOCK) WHERE templateId = @TemplateId;

        IF @TemplateId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF @SpecimenSiteId IS NOT NULL
             AND NOT EXISTS (SELECT 1 FROM dbo.SpecimenSiteMaster
                             WHERE specimenSiteId = @SpecimenSiteId
                               AND (isActive = 1 OR specimenSiteId = @SavedSiteId))
            SET @Result = -3;
        ELSE IF (SELECT COUNT(*) FROM STRING_SPLIT(ISNULL(@StainIds, ''), ',')
                 WHERE LTRIM(RTRIM(value)) <> '' AND TRY_CAST(LTRIM(RTRIM(value)) AS INT) IS NULL) > 0
             OR EXISTS (SELECT 1
                        FROM @Stains x
                        LEFT JOIN dbo.StainMaster s ON s.stainId = x.stainId
                        LEFT JOIN dbo.HistoReportTemplateStainMapping sm
                               ON sm.templateId = @TemplateId AND sm.stainId = x.stainId
                        WHERE s.stainId IS NULL OR (s.isActive = 0 AND sm.stainId IS NULL))
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM dbo.HistoReportTemplateMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE templateName = @TemplateName AND templateId <> @TemplateId)
            SET @Result = -2;
        ELSE
        BEGIN
            IF @TemplateId = 0
            BEGIN
                INSERT INTO dbo.HistoReportTemplateMaster
                    (templateName, specimenSiteId, grossTemplate, microscopyTemplate, diagnosisTemplate,
                     hasSynopticChecklist, isActive, createdBy)
                VALUES (@TemplateName, @SpecimenSiteId, @GrossTemplate, @MicroscopyTemplate, @DiagnosisTemplate,
                        @HasSynopticChecklist, @IsActive, @ModifiedBy);
                SET @TemplateId = CAST(SCOPE_IDENTITY() AS INT);
                SET @Result = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.HistoReportTemplateMaster SET
                    templateName         = @TemplateName,
                    specimenSiteId       = @SpecimenSiteId,
                    grossTemplate        = @GrossTemplate,
                    microscopyTemplate   = @MicroscopyTemplate,
                    diagnosisTemplate    = @DiagnosisTemplate,
                    hasSynopticChecklist = @HasSynopticChecklist,
                    isActive             = @IsActive,
                    lastModifiedBy       = @ModifiedBy,
                    lastModifiedOn       = SYSDATETIME()
                WHERE templateId = @TemplateId;

                -- a site-specific template can only be the default of its own site
                IF @SpecimenSiteId IS NOT NULL
                    UPDATE dbo.SpecimenSiteMaster SET
                        defaultTemplateId = NULL,
                        lastModifiedBy    = @ModifiedBy,
                        lastModifiedOn    = SYSDATETIME()
                    WHERE defaultTemplateId = @TemplateId AND specimenSiteId <> @SpecimenSiteId;

                DELETE FROM dbo.HistoReportTemplateStainMapping WHERE templateId = @TemplateId;
                SET @Result = 2;
            END

            INSERT INTO dbo.HistoReportTemplateStainMapping (templateId, stainId, sequenceNo, createdBy)
            SELECT @TemplateId, stainId, ROW_NUMBER() OVER (ORDER BY sequenceNo), @ModifiedBy
            FROM @Stains;
        END

        COMMIT;
        SELECT @Result AS Result, @TemplateId AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
