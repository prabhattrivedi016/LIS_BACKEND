-- Seeds Department Master with the departments, report formats and department heads the screen
-- started with (the former frontend dummy data). Inserts only rows that are missing (by name / code),
-- so it is safe to run more than once and never overwrites edits.

-- report formats + department heads
MERGE dbo.DepartmentOptionMaster AS t
USING (VALUES
    ('reportFormat', 'Tabular'),
    ('reportFormat', 'Descriptive'),
    ('reportFormat', 'Culture & sensitivity'),
    ('reportFormat', 'Allergy class'),
    ('head',         '[Dr. Pathologist Name]'),
    ('head',         '[Microbiologist]')
) AS s (optionType, optionName)
ON t.optionType = s.optionType AND t.optionName = s.optionName
WHEN NOT MATCHED THEN
    INSERT (optionType, optionName, isActive, createdBy) VALUES (s.optionType, s.optionName, 1, 'system');
GO

-- departments (report format / head linked by name)
INSERT INTO dbo.DepartmentMaster
    (departmentName, departmentCode, reportFormatId, reportFormat, headId, head,
     printOnSeparatePage, printPatientPhoto, reportFooterNote, isActive, createdBy)
SELECT s.departmentName, s.departmentCode, f.optionId, f.optionName, h.optionId, h.optionName,
       1, 1, NULL, 1, 'system'
FROM (VALUES
    (1, 'Haematology',          'HEM', 'Tabular',               '[Dr. Pathologist Name]'),
    (2, 'Biochemistry',         'BIO', 'Tabular',               '[Dr. Pathologist Name]'),
    (3, 'Clinical Pathology',   'CP',  'Tabular',               '[Dr. Pathologist Name]'),
    (4, 'Microbiology',         'MIC', 'Culture & sensitivity', '[Microbiologist]'),
    (5, 'Histopathology',       'HP',  'Descriptive',           '[Dr. Pathologist Name]'),
    (6, 'Immunology / Allergy', 'IMM', 'Allergy class',         '[Dr. Pathologist Name]')
) AS s (sortOrder, departmentName, departmentCode, reportFormat, head)
LEFT JOIN dbo.DepartmentOptionMaster f ON f.optionType = 'reportFormat' AND f.optionName = s.reportFormat
LEFT JOIN dbo.DepartmentOptionMaster h ON h.optionType = 'head'         AND h.optionName = s.head
WHERE NOT EXISTS (SELECT 1 FROM dbo.DepartmentMaster d
                  WHERE d.departmentName = s.departmentName OR d.departmentCode = s.departmentCode)
ORDER BY s.sortOrder;
GO
