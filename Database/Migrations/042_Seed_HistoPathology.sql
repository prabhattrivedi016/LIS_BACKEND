-- Seed rows for the Histo Pathology masters (migration 041): fixatives and stain types, the stains the
-- templates order, three specimen sites (SNOMED CT body structure codes) and their report templates.
-- Rows are matched by name, so an edited or already seeded row is left as it is. Safe to run more than once.

SET NOCOUNT ON;

MERGE dbo.HistoOptionMaster AS t
USING (VALUES
    ('fixative', N'10% NBF'), ('fixative', N'Bouin''s'), ('fixative', N'70% Alcohol'),
    ('stainType', N'Routine'), ('stainType', N'Special'), ('stainType', N'IHC')
) AS s (optionType, optionName)
ON t.optionType = s.optionType AND t.optionName = s.optionName
WHEN NOT MATCHED THEN
    INSERT (optionType, optionName, createdBy) VALUES (s.optionType, s.optionName, 'system');
GO

MERGE dbo.StainMaster AS t
USING (
    SELECT s.stainName, s.stainCode, o.optionId AS stainTypeId, s.charge
    FROM (VALUES
        (N'H&E',  'HE',   N'Routine', 0),
        (N'PAS',  'PAS',  N'Special', 400),
        (N'ER',   'ER',   N'IHC',     1500),
        (N'PR',   'PR',   N'IHC',     1500),
        (N'HER2', 'HER2', N'IHC',     2000)
    ) AS s (stainName, stainCode, typeName, charge)
    JOIN dbo.HistoOptionMaster o ON o.optionType = 'stainType' AND o.optionName = s.typeName
) AS s
ON t.stainName = s.stainName
WHEN NOT MATCHED THEN
    INSERT (stainName, stainCode, stainTypeId, charge, createdBy)
    VALUES (s.stainName, s.stainCode, s.stainTypeId, s.charge, 'system');
GO

DECLARE @nbf INT = (SELECT optionId FROM dbo.HistoOptionMaster WHERE optionType = 'fixative' AND optionName = N'10% NBF');

MERGE dbo.SpecimenSiteMaster AS t
USING (VALUES
    (N'Breast',      'BRST', '76752008'),
    (N'Gallbladder', 'GB',   '28231008'),
    (N'Endometrium', 'ENDO', '2739003')
) AS s (siteName, siteCode, snomedCode)
ON t.siteName = s.siteName
WHEN NOT MATCHED THEN
    INSERT (siteName, siteCode, snomedCode, fixativeId, createdBy)
    VALUES (s.siteName, s.siteCode, s.snomedCode, @nbf, 'system');
GO

MERGE dbo.HistoReportTemplateMaster AS t
USING (
    SELECT s.templateName, ss.specimenSiteId, s.grossTemplate, s.microscopyTemplate, s.diagnosisTemplate, s.synoptic
    FROM (VALUES
        (N'Breast - Core biopsy', N'Breast',
         N'<p>Received in formalin, labelled with the patient''s name, [ ] linear grey-white cores of tissue measuring [ ] to [ ] cm in length and [ ] cm in diameter. Cold ischaemia time: [ ] min. Entirely submitted in [ ] cassette(s).</p>',
         N'<p>Sections show cores of breast tissue with [ ]. Tumour type: [ ]. Nottingham grade: tubule formation [ ], nuclear pleomorphism [ ], mitoses [ ] - total score [ ] (grade [ ]). Lymphovascular invasion: [ ]. DCIS: [ ]. Microcalcification: [ ].</p>',
         N'<p><strong>Breast, [left / right], core biopsy:</strong> [ ]</p><p>ER: [ ] %, PR: [ ] %, HER2: [ ] (see IHC report).</p>',
         1),
        (N'Gallbladder - Cholecystectomy', N'Gallbladder',
         N'<p>Received in formalin an opened / unopened gallbladder measuring [ ] x [ ] x [ ] cm. Serosa: [ ]. Wall thickness: [ ] cm. Mucosa: [ ]. Calculi: [ ] (number, size [ ] cm, colour [ ]). Cystic duct lymph node: [ ]. Representative sections submitted in [ ] cassette(s).</p>',
         N'<p>Sections show gallbladder wall with [ ] mucosa, [ ] Rokitansky-Aschoff sinuses and [ ] chronic inflammation in the lamina propria and muscle layer. No dysplasia or malignancy is seen.</p>',
         N'<p><strong>Gallbladder, cholecystectomy:</strong> [Chronic calculous cholecystitis].</p>',
         0),
        (N'Endometrial curettage', N'Endometrium',
         N'<p>Received in formalin multiple grey-brown soft tissue fragments, together measuring [ ] x [ ] x [ ] cm. Entirely submitted in [ ] cassette(s).</p>',
         N'<p>Sections show endometrial glands and stroma in the [proliferative / secretory] phase. [ ]. No atypia or malignancy is seen.</p>',
         N'<p><strong>Endometrium, curettage:</strong> [ ]</p>',
         0)
    ) AS s (templateName, siteName, grossTemplate, microscopyTemplate, diagnosisTemplate, synoptic)
    JOIN dbo.SpecimenSiteMaster ss ON ss.siteName = s.siteName
) AS s
ON t.templateName = s.templateName
WHEN NOT MATCHED THEN
    INSERT (templateName, specimenSiteId, grossTemplate, microscopyTemplate, diagnosisTemplate, hasSynopticChecklist, createdBy)
    VALUES (s.templateName, s.specimenSiteId, s.grossTemplate, s.microscopyTemplate, s.diagnosisTemplate, s.synoptic, 'system');
GO

-- default stains of each template, in this order
MERGE dbo.HistoReportTemplateStainMapping AS t
USING (
    SELECT tm.templateId, st.stainId, s.sequenceNo
    FROM (VALUES
        (N'Breast - Core biopsy', N'H&E', 1), (N'Breast - Core biopsy', N'ER', 2),
        (N'Breast - Core biopsy', N'PR', 3), (N'Breast - Core biopsy', N'HER2', 4),
        (N'Gallbladder - Cholecystectomy', N'H&E', 1),
        (N'Endometrial curettage', N'H&E', 1), (N'Endometrial curettage', N'PAS', 2)
    ) AS s (templateName, stainName, sequenceNo)
    JOIN dbo.HistoReportTemplateMaster tm ON tm.templateName = s.templateName
    JOIN dbo.StainMaster st ON st.stainName = s.stainName
) AS s
ON t.templateId = s.templateId AND t.stainId = s.stainId
WHEN NOT MATCHED THEN
    INSERT (templateId, stainId, sequenceNo, createdBy) VALUES (s.templateId, s.stainId, s.sequenceNo, 'system');
GO

-- each seeded site opens its own template by default (only where none is set yet)
UPDATE ss SET defaultTemplateId = tm.templateId
FROM dbo.SpecimenSiteMaster ss
JOIN dbo.HistoReportTemplateMaster tm ON tm.specimenSiteId = ss.specimenSiteId
WHERE ss.defaultTemplateId IS NULL
  AND tm.templateName IN (N'Breast - Core biopsy', N'Gallbladder - Cholecystectomy', N'Endometrial curettage');
GO
