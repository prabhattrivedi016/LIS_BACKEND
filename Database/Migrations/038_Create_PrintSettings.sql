-- Print Settings (Admin controller). centerId 0 / roleId 0 = "Default" (used when nothing more
-- specific is saved), so centerId / roleId have no foreign key; the SPs check them.
--   dbo.PrintHeaderFooterMaster    : Header-Footer tab (HTML), one per center + role + report type + header/footer
--   dbo.PrintSequenceMapping       : Sequence Mapping tab, one per center + role + sequence type
--                                    (sequenceType = dbo.SequenceMaster.name: UHID / Lab / Bill / Receipt)
--   dbo.DoctorSignatureMaster      : Doctor Signature tab (image as a base64 data URL), one per center + doctor
--   dbo.LetterHeadMaster           : Letter Head tab (image + paddings), one per center + report type
--   dbo.ReportFooterRemarkMaster   : Footer Remark tab, one per test name
--   dbo.NablLogoMapping            : NABL Logo tab, one per center + department + investigation (0 = all tests)
--   dbo.LabReportPrintSettingMaster: Lab Report Print Settings tab, one JSON of overrides per center
-- dbo.InvestigationMaster gets departmentId (NABL Logo lists a department's tests) and the NABL tests.
-- Every table has the six audit columns (triggers: migration 999). Seeded with 2-3 rows each.
-- Safe to run more than once.

IF COL_LENGTH('dbo.InvestigationMaster', 'departmentId') IS NULL
    ALTER TABLE dbo.InvestigationMaster ADD departmentId INT NULL
        CONSTRAINT FK_InvestigationMaster_department REFERENCES dbo.DepartmentMaster (departmentId);
GO

MERGE dbo.InvestigationMaster AS t
USING (VALUES
    (1, 'LIP', 'Lipid Profile', 2), (2, 'LFT', 'Liver Function Test (LFT)', 2),
    (3, 'CBC', 'Complete Blood Count (CBC)', 1), (4, 'KFT', 'Kidney Function Test (KFT)', 2),
    (5, 'IRN', 'Iron Studies', 2), (6, 'ESR', 'ESR', 1), (7, 'PS', 'Peripheral Smear', 1),
    (8, 'HBA1C', 'HbA1c', 2), (9, 'URE', 'Urine Routine', 3), (10, 'UCS', 'Urine Culture', 4),
    (11, 'BXS', 'Biopsy - Small', 5), (12, 'IGE', 'IgE Total', 6)
) AS s (investigationId, investigationCode, investigationName, departmentId)
ON t.investigationId = s.investigationId
WHEN MATCHED AND t.departmentId IS NULL THEN UPDATE SET departmentId = s.departmentId
WHEN NOT MATCHED THEN
    INSERT (investigationId, investigationCode, investigationName, departmentId, createdBy)
    VALUES (s.investigationId, s.investigationCode, s.investigationName, s.departmentId, 'system');
GO

IF OBJECT_ID('dbo.PrintHeaderFooterMaster', 'U') IS NULL
CREATE TABLE dbo.PrintHeaderFooterMaster
(
        headerId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PrintHeaderFooterMaster PRIMARY KEY,
        centerId       INT              NOT NULL,   -- 0 = Default
        roleId         INT              NOT NULL,   -- 0 = Default
        typeId         INT              NOT NULL,   -- 1 Lab Report, 2 Bill Receipt, 3 Sample Receipt, 4 Home Collection Slip
        isHeader       BIT              NOT NULL,   -- 1 = header, 0 = footer
        headerBody     NVARCHAR(MAX)    NOT NULL,   -- HTML
        isActive       BIT              NOT NULL CONSTRAINT DF_PrintHeaderFooterMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_PrintHeaderFooterMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_PrintHeaderFooterMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_PrintHeaderFooterMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_PrintHeaderFooterMaster_combo UNIQUE (centerId, roleId, typeId, isHeader)
);
GO

IF OBJECT_ID('dbo.PrintSequenceMapping', 'U') IS NULL
CREATE TABLE dbo.PrintSequenceMapping
(
        mappingId      INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PrintSequenceMapping PRIMARY KEY,
        centerId       INT              NOT NULL,   -- 0 = Default
        roleId         INT              NOT NULL,   -- 0 = Default
        sequenceType   VARCHAR(20)      NOT NULL,   -- dbo.SequenceMaster.name: UHID / Lab / Bill / Receipt
        sequenceId     INT              NOT NULL
            CONSTRAINT FK_PrintSequenceMapping_sequence REFERENCES dbo.SequenceMaster (sequenceId),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_PrintSequenceMapping_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_PrintSequenceMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_PrintSequenceMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_PrintSequenceMapping_combo UNIQUE (centerId, roleId, sequenceType)
);
GO

IF OBJECT_ID('dbo.DoctorSignatureMaster', 'U') IS NULL
CREATE TABLE dbo.DoctorSignatureMaster
(
        signatureId    INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_DoctorSignatureMaster PRIMARY KEY,
        centerId       INT              NOT NULL,   -- 0 = Default
        doctorId       INT              NOT NULL
            CONSTRAINT FK_DoctorSignatureMaster_doctor REFERENCES dbo.DoctorMaster (doctorId),
        xSign          INT              NOT NULL,   -- 0-1000 px from the left
        ySign          INT              NOT NULL,   -- 0-1000 px from the top
        signature      NVARCHAR(MAX)    NOT NULL,   -- image, base64 data URL
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_DoctorSignatureMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_DoctorSignatureMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_DoctorSignatureMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_DoctorSignatureMaster_center_doctor UNIQUE (centerId, doctorId)
);
GO

IF OBJECT_ID('dbo.LetterHeadMaster', 'U') IS NULL
CREATE TABLE dbo.LetterHeadMaster
(
        letterHeadId   INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_LetterHeadMaster PRIMARY KEY,
        centerId       INT              NOT NULL,   -- 0 = Default
        typeId         INT              NOT NULL,   -- 1 Lab Report, 2 Bill Receipt, 3 Sample Receipt
        paddingLeft    INT              NOT NULL,
        paddingRight   INT              NOT NULL,
        paddingTop     INT              NOT NULL,
        paddingBottom  INT              NOT NULL,
        image          NVARCHAR(MAX)    NOT NULL,   -- base64 data URL
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_LetterHeadMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LetterHeadMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_LetterHeadMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_LetterHeadMaster_center_type UNIQUE (centerId, typeId)
);
GO

IF OBJECT_ID('dbo.ReportFooterRemarkMaster', 'U') IS NULL
CREATE TABLE dbo.ReportFooterRemarkMaster
(
        remarkId       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ReportFooterRemarkMaster PRIMARY KEY,
        testName       VARCHAR(100)     NOT NULL,
        remark         VARCHAR(500)     NOT NULL,
        isActive       BIT              NOT NULL CONSTRAINT DF_ReportFooterRemarkMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_ReportFooterRemarkMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_ReportFooterRemarkMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_ReportFooterRemarkMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_ReportFooterRemarkMaster_testName UNIQUE (testName)
);
GO

IF OBJECT_ID('dbo.NablLogoMapping', 'U') IS NULL
CREATE TABLE dbo.NablLogoMapping
(
        nablId          INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_NablLogoMapping PRIMARY KEY,
        centerId        INT              NOT NULL,   -- 0 = Default
        departmentId    INT              NOT NULL
            CONSTRAINT FK_NablLogoMapping_department REFERENCES dbo.DepartmentMaster (departmentId),
        investigationId INT              NOT NULL,   -- 0 = every test of the department
        useDefaultLogo  BIT              NOT NULL CONSTRAINT DF_NablLogoMapping_useDefaultLogo DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_NablLogoMapping_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_NablLogoMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_NablLogoMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_NablLogoMapping_combo UNIQUE (centerId, departmentId, investigationId)
);
GO

IF OBJECT_ID('dbo.LabReportPrintSettingMaster', 'U') IS NULL
CREATE TABLE dbo.LabReportPrintSettingMaster
(
        settingId      INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_LabReportPrintSettingMaster PRIMARY KEY,
        centerId       INT              NOT NULL,
        settingsJson   NVARCHAR(MAX)    NOT NULL,   -- { "headerHeight": "200", ... } only the overridden settings
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL CONSTRAINT DF_LabReportPrintSettingMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LabReportPrintSettingMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_LabReportPrintSettingMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_LabReportPrintSettingMaster_center UNIQUE (centerId)
);
GO

-- sample rows (only while each table is empty)
IF NOT EXISTS (SELECT 1 FROM dbo.PrintHeaderFooterMaster)
INSERT INTO dbo.PrintHeaderFooterMaster (centerId, roleId, typeId, isHeader, headerBody, createdBy) VALUES
 (1, 0, 1, 1, N'<table style="width:100%"><tbody><tr><td><b>Patient:</b> {{PatientName}}</td><td><b>Age/Gender:</b> {{AgeGender}}</td></tr><tr><td><b>UHID:</b> {{UHID}}</td><td><b>Lab No:</b> {{LabNo}}</td></tr><tr><td><b>Ref. By:</b> {{ReferDoctor}}</td><td><b>Reported:</b> {{ReportDate}}</td></tr></tbody></table>', 'system'),
 (1, 0, 1, 0, N'<p style="text-align:center"><i>This report is for the referring doctor. Correlate clinically.</i></p>', 'system'),
 (0, 0, 2, 1, N'<p style="text-align:center"><b>GWT Diagnostics</b> - Bill Receipt</p>', 'system');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PrintSequenceMapping)
INSERT INTO dbo.PrintSequenceMapping (centerId, roleId, sequenceType, sequenceId, createdBy)
SELECT 1, 0, s.name, s.sequenceId, 'system'
FROM dbo.SequenceMaster s
WHERE s.centerId = 1 AND s.name IN ('UHID', 'Bill', 'Receipt')
  AND s.sequenceId = (SELECT MIN(x.sequenceId) FROM dbo.SequenceMaster x WHERE x.centerId = 1 AND x.name = s.name);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DoctorSignatureMaster)
INSERT INTO dbo.DoctorSignatureMaster (centerId, doctorId, xSign, ySign, signature, createdBy)
SELECT 1, d.doctorId, 20, 10,
       CASE WHEN d.doctorName LIKE 'Dwarika%' THEN 'data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIzMjAiIGhlaWdodD0iMTEwIiB2aWV3Qm94PSIwIDAgMzIwIDExMCI+PHJlY3Qgd2lkdGg9IjMyMCIgaGVpZ2h0PSIxMTAiIGZpbGw9IndoaXRlIi8+PHRleHQgeD0iMjAiIHk9IjYyIiBmb250LWZhbWlseT0iU2Vnb2UgU2NyaXB0LCBCcnVzaCBTY3JpcHQgTVQsIGN1cnNpdmUiIGZvbnQtc2l6ZT0iMzQiIGZpbGw9IiMxZTNhOGEiPkRyLiBELiBTaGFybWE8L3RleHQ+PHBhdGggZD0iTTIwIDc2IEMgMTEwIDY2LCAyMDAgOTAsIDI5NiA3MCIgc3Ryb2tlPSIjMWUzYThhIiBzdHJva2Utd2lkdGg9IjIiIGZpbGw9Im5vbmUiLz48L3N2Zz4=' ELSE 'data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIzMjAiIGhlaWdodD0iMTEwIiB2aWV3Qm94PSIwIDAgMzIwIDExMCI+PHJlY3Qgd2lkdGg9IjMyMCIgaGVpZ2h0PSIxMTAiIGZpbGw9IndoaXRlIi8+PHRleHQgeD0iMjAiIHk9IjYyIiBmb250LWZhbWlseT0iU2Vnb2UgU2NyaXB0LCBCcnVzaCBTY3JpcHQgTVQsIGN1cnNpdmUiIGZvbnQtc2l6ZT0iMzQiIGZpbGw9IiMxZTNhOGEiPkRyLiBSLiBTaGFybWE8L3RleHQ+PHBhdGggZD0iTTIwIDc2IEMgMTEwIDY2LCAyMDAgOTAsIDI5NiA3MCIgc3Ryb2tlPSIjMWUzYThhIiBzdHJva2Utd2lkdGg9IjIiIGZpbGw9Im5vbmUiLz48L3N2Zz4=' END, 'system'
FROM dbo.DoctorMaster d
WHERE d.doctorId IN (SELECT TOP 2 doctorId FROM dbo.DoctorMaster ORDER BY doctorId);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LetterHeadMaster)
INSERT INTO dbo.LetterHeadMaster (centerId, typeId, paddingLeft, paddingRight, paddingTop, paddingBottom, image, createdBy)
SELECT c.centerId, 1, v.l, v.r, v.t, v.b, v.img, 'system'
FROM (VALUES (1, 200, 200, 200, 200, 'data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSI4MDAiIGhlaWdodD0iMTQwIiB2aWV3Qm94PSIwIDAgODAwIDE0MCI+PHJlY3Qgd2lkdGg9IjgwMCIgaGVpZ2h0PSIxNDAiIGZpbGw9IndoaXRlIi8+PHJlY3Qgd2lkdGg9IjgwMCIgaGVpZ2h0PSIxMCIgZmlsbD0iIzBlM2E2YiIvPjxjaXJjbGUgY3g9IjcwIiBjeT0iNzIiIHI9IjM4IiBmaWxsPSIjMGUzYTZiIi8+PHRleHQgeD0iNzAiIHk9Ijg0IiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtd2VpZ2h0PSJib2xkIiBmb250LXNpemU9IjMwIiBmaWxsPSJ3aGl0ZSI+RzwvdGV4dD48dGV4dCB4PSIxMzAiIHk9IjcwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtd2VpZ2h0PSJib2xkIiBmb250LXNpemU9IjM0IiBmaWxsPSIjMGUzYTZiIj5HV1QgVk5TPC90ZXh0Pjx0ZXh0IHg9IjEzMCIgeT0iMTAwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTYiIGZpbGw9IiM0NzU1NjkiPkRpYWdub3N0aWNzICZhbXA7IFBhdGhvbG9neSBMYWJvcmF0b3J5IC0gMjR4NyBIb21lIENvbGxlY3Rpb248L3RleHQ+PHJlY3QgeT0iMTMwIiB3aWR0aD0iODAwIiBoZWlnaHQ9IjQiIGZpbGw9IiMwZTNhNmIiLz48L3N2Zz4='),
             (4, 180, 180, 220, 160, 'data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSI4MDAiIGhlaWdodD0iMTQwIiB2aWV3Qm94PSIwIDAgODAwIDE0MCI+PHJlY3Qgd2lkdGg9IjgwMCIgaGVpZ2h0PSIxNDAiIGZpbGw9IndoaXRlIi8+PHJlY3Qgd2lkdGg9IjgwMCIgaGVpZ2h0PSIxMCIgZmlsbD0iIzBmNzY2ZSIvPjxjaXJjbGUgY3g9IjcwIiBjeT0iNzIiIHI9IjM4IiBmaWxsPSIjMGY3NjZlIi8+PHRleHQgeD0iNzAiIHk9Ijg0IiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtd2VpZ2h0PSJib2xkIiBmb250LXNpemU9IjMwIiBmaWxsPSJ3aGl0ZSI+RzwvdGV4dD48dGV4dCB4PSIxMzAiIHk9IjcwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtd2VpZ2h0PSJib2xkIiBmb250LXNpemU9IjM0IiBmaWxsPSIjMGY3NjZlIj5HV1QgTkVXREVMSEk8L3RleHQ+PHRleHQgeD0iMTMwIiB5PSIxMDAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNiIgZmlsbD0iIzQ3NTU2OSI+RGlhZ25vc3RpY3MgJmFtcDsgUGF0aG9sb2d5IExhYm9yYXRvcnkgLSAyNHg3IEhvbWUgQ29sbGVjdGlvbjwvdGV4dD48cmVjdCB5PSIxMzAiIHdpZHRoPSI4MDAiIGhlaWdodD0iNCIgZmlsbD0iIzBmNzY2ZSIvPjwvc3ZnPg==')) AS v (centerId, l, r, t, b, img)
JOIN dbo.CenterMaster c ON c.centerId = v.centerId;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ReportFooterRemarkMaster)
INSERT INTO dbo.ReportFooterRemarkMaster (testName, remark, isActive, createdBy) VALUES
 ('Lipid Profile', 'Fasting of 10-12 hours is recommended before sample collection.', 1, 'system'),
 ('HbA1c', 'Reflects average blood glucose over the past 2-3 months.', 1, 'system'),
 ('Thyroid Profile', 'Values may vary with time of collection and medication.', 0, 'system');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.NablLogoMapping)
INSERT INTO dbo.NablLogoMapping (centerId, departmentId, investigationId, useDefaultLogo, createdBy) VALUES
 (1, 2, 0, 1, 'system'),
 (1, 1, 3, 1, 'system');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LabReportPrintSettingMaster)
INSERT INTO dbo.LabReportPrintSettingMaster (centerId, settingsJson, createdBy) VALUES
 (1, N'{"headerHeight":"200","footerX":"-10","themeColor":"#B94A52","showDepartmentName":"0"}', 'system'),
 (4, N'{"themeColor":"#0F766E","baseTextSize":"13"}', 'system');
GO
