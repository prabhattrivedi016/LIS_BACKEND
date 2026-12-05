CREATE OR ALTER PROCEDURE dbo.usp_GetSpecimenSiteMaster
    @SpecimenSiteId INT = NULL,  -- one site
    @IsActive       BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Specimen Site (Topography) page; fixativeName from dbo.HistoOptionMaster,
    -- defaultTemplateName from dbo.HistoReportTemplateMaster
    SELECT ss.specimenSiteId, ss.siteName, ss.siteCode, ss.snomedCode,
           ss.fixativeId, f.optionName AS fixativeName,
           ss.defaultTemplateId, t.templateName AS defaultTemplateName,
           CAST(ss.isActive AS INT) AS isActive,
           ss.createdBy, ss.createdOn, ss.lastModifiedBy, ss.lastModifiedOn, ss.uniqueId
    FROM dbo.SpecimenSiteMaster ss
    LEFT JOIN dbo.HistoOptionMaster f ON f.optionId = ss.fixativeId
    LEFT JOIN dbo.HistoReportTemplateMaster t ON t.templateId = ss.defaultTemplateId
    WHERE (@SpecimenSiteId IS NULL OR ss.specimenSiteId = @SpecimenSiteId)
      AND (@IsActive IS NULL OR ss.isActive = @IsActive)
    ORDER BY ss.siteName
    OPTION (RECOMPILE);
END
