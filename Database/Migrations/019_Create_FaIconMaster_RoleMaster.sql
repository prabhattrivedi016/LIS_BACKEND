-- dbo.FaIconMaster: the icons a role can show (Role Master "Role Icon").
--   faIconClass = the image file name in the frontend's src/assets/roleIcons (webp), e.g. 'lab.webp'.
--   (Named faIcon* for a later switch to Font Awesome; for now every icon is an image.)
--   ids 1-26 are the same as the HIS application's role icons; 27 = Canteen.
-- dbo.RoleMaster: the roles.
--   centerId       = the center (branch) the role was created in
--   mappingCenters = dbo.CenterMaster ids the role is active in, comma separated, e.g. '1,4'
--   faIconId       = dbo.FaIconMaster.faIconId; faIconName / faIconClass copied by the SP
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
--   roleName is unique (roles are shared by the centers in mappingCenters).
-- Safe to run more than once.

IF OBJECT_ID('dbo.FaIconMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FaIconMaster
    (
        faIconId    INT              NOT NULL
            CONSTRAINT PK_FaIconMaster PRIMARY KEY,
        faIconName  VARCHAR(50)      NOT NULL,
        faIconClass VARCHAR(100)     NOT NULL,
        isActive    BIT              NOT NULL
            CONSTRAINT DF_FaIconMaster_isActive DEFAULT (1),
        createdOn   DATETIME2(0)     NOT NULL
            CONSTRAINT DF_FaIconMaster_createdOn DEFAULT (SYSDATETIME()),
        uniqueId    UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_FaIconMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_FaIconMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_FaIconMaster_faIconClass UNIQUE (faIconClass)
    );
END
GO

MERGE dbo.FaIconMaster AS t
USING (VALUES
    (1,  'Accountant',         'accountant.webp'),
    (2,  'Admin',              'admin.webp'),
    (3,  'Anesthesia',         'anesthesia.webp'),
    (4,  'Avatar',             'avatar.webp'),
    (5,  'Blood Bank',         'blood-bank.webp'),
    (6,  'Camp',               'camp.webp'),
    (7,  'Cardiology',         'cardiology.webp'),
    (8,  'CT Scan',            'ct-scan.webp'),
    (9,  'Day Care',           'day-care.webp'),
    (10, 'Dialysis',           'dialysis.webp'),
    (11, 'Expense Management', 'expense-management.webp'),
    (12, 'Front Office',       'front-office.webp'),
    (13, 'General Store',      'general-store.webp'),
    (14, 'Human Resources',    'human-resources.webp'),
    (15, 'IPD',                'ipd.webp'),
    (16, 'Lab',                'lab.webp'),
    (17, 'Medical Equipment',  'medical-equipment.webp'),
    (18, 'Medical Store',      'medical-store.webp'),
    (19, 'Pharmacy',           'pharmacy.webp'),
    (20, 'Quality Control',    'quality-control.webp'),
    (21, 'Radiology',          'radiology.webp'),
    (22, 'Vaccine',            'vaccine.webp'),
    (23, 'Transport',          'transport.webp'),
    (24, 'Emergency',          'emergency.webp'),
    (25, 'Nursing Ward',       'nursing-ward.webp'),
    (26, 'OT',                 'ot.webp'),
    (27, 'Canteen',            'canteen.webp')
) AS s (faIconId, faIconName, faIconClass)
ON t.faIconId = s.faIconId
WHEN MATCHED THEN UPDATE SET faIconName = s.faIconName, faIconClass = s.faIconClass
WHEN NOT MATCHED THEN INSERT (faIconId, faIconName, faIconClass) VALUES (s.faIconId, s.faIconName, s.faIconClass);
GO

IF OBJECT_ID('dbo.RoleMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RoleMaster
    (
        roleId         INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_RoleMaster PRIMARY KEY,
        centerId       INT              NOT NULL,
        roleName       VARCHAR(50)      NOT NULL,
        mappingCenters VARCHAR(1000)    NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_RoleMaster_isActive DEFAULT (1),
        faIconId       INT              NOT NULL,
        faIconName     VARCHAR(50)      NULL,
        faIconClass    VARCHAR(100)     NULL,
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_RoleMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_RoleMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_RoleMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_RoleMaster_roleName UNIQUE (roleName)
    );
END
GO
