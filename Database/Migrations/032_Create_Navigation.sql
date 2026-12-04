-- Navigation (as in the HIS application):
--   dbo.NavigationIconMaster    : Font Awesome icons a navigation tab can show (Admin/getFaIconList).
--                                 iconClass = the "fa-solid fa-..." class used by the frontend.
--   dbo.NavigationTabMaster     : sidebar tabs (tabName unique, ordered by sequenceNo).
--   dbo.NavigationSubMenuMaster : the pages of a tab (subMenuName unique within the tab, url unique,
--                                 ordered by sequenceNo within the tab). url = the page's route,
--                                 e.g. "/centerMaster" (what the browser shows).
--   dbo.RoleMenuMapping         : Page Mapping, the pages a role sees in a center.
--   dbo.UserFavoriteSubMenu     : a user's Quick Links (at most 5) per center and role.
-- Seeds the menus the frontend had as dummy data, and maps every page to the Admin role in the
-- centers the role works in (only while the mapping table is empty).
-- Safe to run more than once.

IF OBJECT_ID('dbo.NavigationIconMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.NavigationIconMaster
    (
        faIconId  INT              NOT NULL
            CONSTRAINT PK_NavigationIconMaster PRIMARY KEY,
        iconName  VARCHAR(50)      NOT NULL,
        iconClass VARCHAR(100)     NOT NULL,
        isActive  BIT              NOT NULL
            CONSTRAINT DF_NavigationIconMaster_isActive DEFAULT (1),
        createdOn DATETIME2(0)     NOT NULL
            CONSTRAINT DF_NavigationIconMaster_createdOn DEFAULT (SYSDATETIME()),
        uniqueId  UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_NavigationIconMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_NavigationIconMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_NavigationIconMaster_iconClass UNIQUE (iconClass)
    );
END
GO

MERGE dbo.NavigationIconMaster AS t
USING (VALUES
    (1, 'User Shield', 'fa-solid fa-user-shield'), (2, 'House Medical', 'fa-solid fa-house-medical'),
    (3, 'Microscope', 'fa-solid fa-microscope'), (4, 'Disease', 'fa-solid fa-disease'),
    (5, 'Sliders', 'fa-solid fa-sliders'), (6, 'Hand Dots', 'fa-solid fa-hand-dots'),
    (7, 'Gear', 'fa-solid fa-gear'), (8, 'Database', 'fa-solid fa-database'),
    (9, 'Invoice', 'fa-solid fa-file-invoice-dollar'), (10, 'Ban', 'fa-solid fa-ban'),
    (11, 'Notes Medical', 'fa-solid fa-notes-medical'), (12, 'Vials', 'fa-solid fa-vials'),
    (13, 'Pills', 'fa-solid fa-pills'), (14, 'Bed Pulse', 'fa-solid fa-bed-pulse'),
    (15, 'Doctor', 'fa-solid fa-user-doctor'), (16, 'Chart Pie', 'fa-solid fa-chart-pie'),
    (17, 'Users', 'fa-solid fa-users'), (18, 'Flask', 'fa-solid fa-flask'),
    (19, 'Flask Vial', 'fa-solid fa-flask-vial'), (20, 'Vial', 'fa-solid fa-vial'),
    (21, 'Syringe', 'fa-solid fa-syringe'), (22, 'Stethoscope', 'fa-solid fa-stethoscope'),
    (23, 'Heart Pulse', 'fa-solid fa-heart-pulse'), (24, 'Hospital', 'fa-solid fa-hospital'),
    (25, 'Ambulance', 'fa-solid fa-truck-medical'), (26, 'Capsules', 'fa-solid fa-capsules'),
    (27, 'Prescription Bottle', 'fa-solid fa-prescription-bottle-medical'), (28, 'DNA', 'fa-solid fa-dna'),
    (29, 'Virus', 'fa-solid fa-virus'), (30, 'Bacteria', 'fa-solid fa-bacteria'),
    (31, 'Lungs', 'fa-solid fa-lungs'), (32, 'Brain', 'fa-solid fa-brain'),
    (33, 'Tooth', 'fa-solid fa-tooth'), (34, 'Eye', 'fa-solid fa-eye'),
    (35, 'X-Ray', 'fa-solid fa-x-ray'), (36, 'File Medical', 'fa-solid fa-file-medical'),
    (37, 'File Waveform', 'fa-solid fa-file-waveform'), (38, 'Clipboard List', 'fa-solid fa-clipboard-list'),
    (39, 'Clipboard Check', 'fa-solid fa-clipboard-check'), (40, 'Receipt', 'fa-solid fa-receipt'),
    (41, 'Wallet', 'fa-solid fa-wallet'), (42, 'Money Bill', 'fa-solid fa-money-bill-wave'),
    (43, 'Credit Card', 'fa-solid fa-credit-card'), (44, 'Calendar Check', 'fa-solid fa-calendar-check'),
    (45, 'Clock', 'fa-solid fa-clock'), (46, 'Bell', 'fa-solid fa-bell'),
    (47, 'Envelope', 'fa-solid fa-envelope'), (48, 'Phone', 'fa-solid fa-phone'),
    (49, 'Print', 'fa-solid fa-print'), (50, 'Chart Line', 'fa-solid fa-chart-line'),
    (51, 'Chart Column', 'fa-solid fa-chart-column'), (52, 'Table List', 'fa-solid fa-table-list'),
    (53, 'List Check', 'fa-solid fa-list-check'), (54, 'Boxes', 'fa-solid fa-boxes-stacked'),
    (55, 'Warehouse', 'fa-solid fa-warehouse'), (56, 'Cart', 'fa-solid fa-cart-shopping'),
    (57, 'Building', 'fa-solid fa-building'), (58, 'House', 'fa-solid fa-house'),
    (59, 'User', 'fa-solid fa-user'), (60, 'User Gear', 'fa-solid fa-user-gear'),
    (61, 'User Plus', 'fa-solid fa-user-plus'), (62, 'Users Gear', 'fa-solid fa-users-gear'),
    (63, 'ID Card', 'fa-solid fa-id-card'), (64, 'Key', 'fa-solid fa-key'),
    (65, 'Lock', 'fa-solid fa-lock'), (66, 'Shield', 'fa-solid fa-shield-halved'),
    (67, 'Tools', 'fa-solid fa-screwdriver-wrench'), (68, 'Wrench', 'fa-solid fa-wrench'),
    (69, 'Gears', 'fa-solid fa-gears'), (70, 'Sitemap', 'fa-solid fa-sitemap'),
    (71, 'Layers', 'fa-solid fa-layer-group'), (72, 'Folder Open', 'fa-solid fa-folder-open'),
    (73, 'Book', 'fa-solid fa-book'), (74, 'Book Medical', 'fa-solid fa-book-medical'),
    (75, 'Briefcase Medical', 'fa-solid fa-briefcase-medical'), (76, 'Medical Kit', 'fa-solid fa-kit-medical'),
    (77, 'Droplet', 'fa-solid fa-droplet'), (78, 'Temperature', 'fa-solid fa-temperature-high'),
    (79, 'Weight Scale', 'fa-solid fa-weight-scale'), (80, 'Person Walking', 'fa-solid fa-person-walking'),
    (81, 'Motorcycle', 'fa-solid fa-motorcycle'), (82, 'Map Location', 'fa-solid fa-map-location-dot'),
    (83, 'Location', 'fa-solid fa-location-dot'), (84, 'Globe', 'fa-solid fa-globe'),
    (85, 'Star', 'fa-solid fa-star'), (86, 'Thumbs Up', 'fa-solid fa-thumbs-up'),
    (87, 'Comments', 'fa-solid fa-comments'), (88, 'Headset', 'fa-solid fa-headset'),
    (89, 'Info', 'fa-solid fa-circle-info'), (90, 'Search', 'fa-solid fa-magnifying-glass'),
    (91, 'Filter', 'fa-solid fa-filter'), (92, 'Download', 'fa-solid fa-download'),
    (93, 'Upload', 'fa-solid fa-upload'), (94, 'Cloud', 'fa-solid fa-cloud'),
    (95, 'Rotate', 'fa-solid fa-rotate')
) AS s (faIconId, iconName, iconClass)
ON t.faIconId = s.faIconId
WHEN MATCHED THEN UPDATE SET iconName = s.iconName, iconClass = s.iconClass
WHEN NOT MATCHED THEN INSERT (faIconId, iconName, iconClass) VALUES (s.faIconId, s.iconName, s.iconClass);
GO

IF OBJECT_ID('dbo.NavigationTabMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.NavigationTabMaster
    (
        tabId          INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_NavigationTabMaster PRIMARY KEY,
        tabName        VARCHAR(30)      NOT NULL,
        faIconId       INT              NOT NULL
            CONSTRAINT FK_NavigationTabMaster_icon REFERENCES dbo.NavigationIconMaster (faIconId),
        iconClass      VARCHAR(100)     NOT NULL,   -- copied from the icon
        sequenceNo     INT              NOT NULL
            CONSTRAINT DF_NavigationTabMaster_sequenceNo DEFAULT (0),
        isActive       BIT              NOT NULL
            CONSTRAINT DF_NavigationTabMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_NavigationTabMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_NavigationTabMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_NavigationTabMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_NavigationTabMaster_tabName UNIQUE (tabName)
    );
END
GO

IF OBJECT_ID('dbo.NavigationSubMenuMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.NavigationSubMenuMaster
    (
        subMenuId      INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_NavigationSubMenuMaster PRIMARY KEY,
        tabId          INT              NOT NULL
            CONSTRAINT FK_NavigationSubMenuMaster_tab REFERENCES dbo.NavigationTabMaster (tabId),
        subMenuName    VARCHAR(50)      NOT NULL,
        url            VARCHAR(100)     NOT NULL,
        sequenceNo     INT              NOT NULL
            CONSTRAINT DF_NavigationSubMenuMaster_sequenceNo DEFAULT (0),
        isActive       BIT              NOT NULL
            CONSTRAINT DF_NavigationSubMenuMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_NavigationSubMenuMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        ipAddress      VARCHAR(45)      NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_NavigationSubMenuMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_NavigationSubMenuMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_NavigationSubMenuMaster_url UNIQUE (url),
        CONSTRAINT UQ_NavigationSubMenuMaster_tab_name UNIQUE (tabId, subMenuName)
    );
END
GO

IF OBJECT_ID('dbo.RoleMenuMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RoleMenuMapping
    (
        roleMenuMappingId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_RoleMenuMapping PRIMARY KEY,
        centerId          INT              NOT NULL
            CONSTRAINT FK_RoleMenuMapping_center REFERENCES dbo.CenterMaster (centerId),
        roleId            INT              NOT NULL
            CONSTRAINT FK_RoleMenuMapping_role REFERENCES dbo.RoleMaster (roleId),
        subMenuId         INT              NOT NULL
            CONSTRAINT FK_RoleMenuMapping_subMenu REFERENCES dbo.NavigationSubMenuMaster (subMenuId),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL
            CONSTRAINT DF_RoleMenuMapping_createdOn DEFAULT (SYSDATETIME()),
        uniqueId          UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_RoleMenuMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_RoleMenuMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_RoleMenuMapping_center_role_subMenu UNIQUE (centerId, roleId, subMenuId)
    );
END
GO

IF OBJECT_ID('dbo.UserFavoriteSubMenu', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserFavoriteSubMenu
    (
        favoriteId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserFavoriteSubMenu PRIMARY KEY,
        userId     INT              NOT NULL,
        centerId   INT              NOT NULL
            CONSTRAINT FK_UserFavoriteSubMenu_center REFERENCES dbo.CenterMaster (centerId),
        roleId     INT              NOT NULL
            CONSTRAINT FK_UserFavoriteSubMenu_role REFERENCES dbo.RoleMaster (roleId),
        subMenuId  INT              NOT NULL
            CONSTRAINT FK_UserFavoriteSubMenu_subMenu REFERENCES dbo.NavigationSubMenuMaster (subMenuId),
        sequenceNo INT              NOT NULL,
        createdOn  DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserFavoriteSubMenu_createdOn DEFAULT (SYSDATETIME()),
        uniqueId   UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserFavoriteSubMenu_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserFavoriteSubMenu_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserFavoriteSubMenu_user_center_role_subMenu UNIQUE (userId, centerId, roleId, subMenuId)
    );
END
GO

-- the tabs and pages the frontend had as dummy data (added when missing; edits are kept)
MERGE dbo.NavigationTabMaster AS t
USING (VALUES
    ('Master',          1, 1),
    ('Home Collection', 2, 2),
    ('Micro Biology',   3, 3),
    ('Histo Pathology', 4, 4),
    ('Common',          5, 5),
    ('Allergy',         6, 6),
    ('Settings',        7, 7)
) AS s (tabName, faIconId, sequenceNo)
ON t.tabName = s.tabName
WHEN NOT MATCHED THEN
    INSERT (tabName, faIconId, iconClass, sequenceNo, createdBy)
    VALUES (s.tabName, s.faIconId,
            (SELECT iconClass FROM dbo.NavigationIconMaster WHERE faIconId = s.faIconId),
            s.sequenceNo, 'system');
GO

MERGE dbo.NavigationSubMenuMaster AS t
USING (
    SELECT tb.tabId, v.subMenuName, v.url, v.sequenceNo
    FROM (VALUES
        ('Master', 'Dashboard',                '/dashboard',                1),
        ('Master', 'Center Master',            '/centerMaster',             2),
        ('Master', 'Role Master',              '/roleMaster',               3),
        ('Master', 'User Master',              '/userMaster',               4),
        ('Master', 'User Group',               '/userGroup',                5),
        ('Master', 'Doctor Master',            '/doctorMaster',             6),
        ('Master', 'Refer Doctor Master',      '/referDoctorMaster',        7),
        ('Master', 'Department Master',        '/departmentMaster',         8),
        ('Master', 'Navigation Pane',          '/navigationPane',           9),
        ('Master', 'User Authorization',       '/userAuthorization',       10),
        ('Master', 'Formula Master',           '/formulaMaster',           11),
        ('Master', 'Print Settings',           '/printSettings',           12),
        ('Master', 'Discount Approval Master', '/discountApprovalMaster',  13),
        ('Master', 'Panel Master',             '/panelMaster',             14),
        ('Master', 'Lab Master',               '/labMaster',               15),
        ('Master', 'Rate List Master',         '/rateListMaster',          16),
        ('Master', 'Payment Mode Master',      '/paymentModeMaster',       17),
        ('Master', 'Rate Manager',             '/rateManager',             18),
        ('Master', 'Location Master',          '/locationMaster',          19),
        ('Master', 'Refer Lab Master',         '/referLabMaster',          20),
        ('Master', 'Sales Master',             '/salesMaster',             21),
        ('Home Collection', 'Field Boy Master',         '/fieldBoyMaster',        1),
        ('Home Collection', 'Collection Area And Slot', '/collectionAreaAndSlot', 2),
        ('Micro Biology', 'Organism',   '/organism',   1),
        ('Micro Biology', 'Antibiotic', '/antibiotic', 2),
        ('Micro Biology', 'AST Panel',  '/astPanel',   3),
        ('Histo Pathology', 'Histo Report Template',      '/histoReportTemplate',    1),
        ('Histo Pathology', 'Specimen Site (Topography)', '/specimenSiteTopography', 2),
        ('Histo Pathology', 'Stain / IHC Marker',         '/stainIHCMarker',         3),
        ('Common', 'Center Configuration', '/centerConfiguration', 1),
        ('Allergy', 'Allergen',            '/allergen',          1),
        ('Allergy', 'Allergy Class Scale', '/allergyClassScale', 2),
        ('Allergy', 'Allergy Panel',       '/allergyPanel',      3),
        ('Settings', 'Company Settings',       '/companySettings',      1),
        ('Settings', 'Lab TAT Monitor',        '/labTATMonitor',        2),
        ('Settings', 'Lab Approval Authority', '/labApprovalAuthority', 3)
    ) AS v (tabName, subMenuName, url, sequenceNo)
    JOIN dbo.NavigationTabMaster tb ON tb.tabName = v.tabName
) AS s
ON t.url = s.url
WHEN NOT MATCHED THEN
    INSERT (tabId, subMenuName, url, sequenceNo, createdBy)
    VALUES (s.tabId, s.subMenuName, s.url, s.sequenceNo, 'system');
GO

-- Page Mapping seed: the Admin role sees every page in each center it works in
IF NOT EXISTS (SELECT 1 FROM dbo.RoleMenuMapping)
BEGIN
    INSERT INTO dbo.RoleMenuMapping (centerId, roleId, subMenuId, createdBy)
    SELECT c.centerId, r.roleId, sm.subMenuId, 'system'
    FROM dbo.RoleMaster r
    JOIN dbo.CenterMaster c
      ON c.centerId = r.centerId
      OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(r.mappingCenters, ''), ',') x
                 WHERE TRY_CAST(x.value AS INT) = c.centerId)
    CROSS JOIN dbo.NavigationSubMenuMaster sm
    WHERE r.roleName = 'Admin';
END
GO
