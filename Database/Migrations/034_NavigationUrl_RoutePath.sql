-- Navigation sub menu urls become the page's route, exactly what the browser shows
-- (e.g. 'Master/CenterMaster' -> '/centerMaster'). The frontend navigates to the url as it is.
-- Safe to run more than once (only rows still holding an old url change).

UPDATE sm SET
    url            = v.newUrl,
    lastModifiedBy = 'system',
    lastModifiedOn = SYSDATETIME()
FROM dbo.NavigationSubMenuMaster sm
JOIN (VALUES
    ('Master/Dashboard', '/dashboard'),
    ('Master/CenterMaster', '/centerMaster'),
    ('Master/RoleMaster', '/roleMaster'),
    ('Master/UserMaster', '/userMaster'),
    ('Master/UserGroup', '/userGroup'),
    ('Master/DoctorMaster', '/doctorMaster'),
    ('Master/ReferDoctorMaster', '/referDoctorMaster'),
    ('Master/DepartmentMaster', '/departmentMaster'),
    ('Master/NavigationPane', '/navigationPane'),
    ('Master/UserAuthorization', '/userAuthorization'),
    ('Master/FormulaMaster', '/formulaMaster'),
    ('Master/PrintSettings', '/printSettings'),
    ('Master/DiscountApprovalMaster', '/discountApprovalMaster'),
    ('Master/PanelMaster', '/panelMaster'),
    ('Master/LabMaster', '/labMaster'),
    ('Master/RateListMaster', '/rateListMaster'),
    ('Master/PaymentModeMaster', '/paymentModeMaster'),
    ('Master/RateManager', '/rateManager'),
    ('Master/LocationMaster', '/locationMaster'),
    ('Master/ReferLabMaster', '/referLabMaster'),
    ('Master/SalesMaster', '/salesMaster'),
    ('HomeCollection/FieldBoyMaster', '/fieldBoyMaster'),
    ('HomeCollection/CollectionAreaAndSlot', '/collectionAreaAndSlot'),
    ('MicroBiology/Organism', '/organism'),
    ('MicroBiology/Antibiotic', '/antibiotic'),
    ('MicroBiology/ASTPanel', '/astPanel'),
    ('HistoPathology/HistoReportTemplate', '/histoReportTemplate'),
    ('HistoPathology/SpecimenSiteTopography', '/specimenSiteTopography'),
    ('HistoPathology/StainIHCMarker', '/stainIHCMarker'),
    ('Common/CenterConfiguration', '/centerConfiguration'),
    ('Allergy/Allergen', '/allergen'),
    ('Allergy/AllergyClassScale', '/allergyClassScale'),
    ('Allergy/AllergyPanel', '/allergyPanel'),
    ('Settings/CompanySettings', '/companySettings'),
    ('Settings/LabTATMonitor', '/labTATMonitor'),
    ('Settings/LabApprovalAuthority', '/labApprovalAuthority')
) AS v (oldUrl, newUrl) ON v.oldUrl = sm.url
WHERE NOT EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster x WHERE x.url = v.newUrl);
GO
