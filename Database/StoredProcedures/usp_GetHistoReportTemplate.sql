CREATE OR ALTER PROCEDURE dbo.usp_GetHistoReportTemplate
    @TemplateId     INT = NULL,  -- one template
    @SpecimenSiteId INT = NULL,  -- the templates usable for that site: its own and the "any site" ones
    @IsActive       BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Histo Report Template page. specimenSiteId NULL = any site.
    -- stainIds / stainNames: the default stains (dbo.HistoReportTemplateStainMapping) in pick order
    SELECT t.templateId, t.templateName, t.specimenSiteId, ss.siteName AS specimenSiteName,
           t.grossTemplate, t.microscopyTemplate, t.diagnosisTemplate,
           CAST(t.hasSynopticChecklist AS INT) AS hasSynopticChecklist,
           m.stainIds, m.stainNames,
           CAST(t.isActive AS INT) AS isActive,
           t.createdBy, t.createdOn, t.lastModifiedBy, t.lastModifiedOn, t.uniqueId
    FROM dbo.HistoReportTemplateMaster t
    LEFT JOIN dbo.SpecimenSiteMaster ss ON ss.specimenSiteId = t.specimenSiteId
    OUTER APPLY (
        SELECT STRING_AGG(CAST(sm.stainId AS VARCHAR(10)), ',') WITHIN GROUP (ORDER BY sm.sequenceNo) AS stainIds,
               STRING_AGG(CAST(s.stainName AS NVARCHAR(MAX)), ', ') WITHIN GROUP (ORDER BY sm.sequenceNo) AS stainNames
        FROM dbo.HistoReportTemplateStainMapping sm
        JOIN dbo.StainMaster s ON s.stainId = sm.stainId
        WHERE sm.templateId = t.templateId
    ) m
    WHERE (@TemplateId IS NULL OR t.templateId = @TemplateId)
      AND (@SpecimenSiteId IS NULL OR t.specimenSiteId IS NULL OR t.specimenSiteId = @SpecimenSiteId)
      AND (@IsActive IS NULL OR t.isActive = @IsActive)
    ORDER BY t.templateName
    OPTION (RECOMPILE);
END
