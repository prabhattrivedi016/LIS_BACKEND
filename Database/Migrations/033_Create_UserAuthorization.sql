-- User Authorization (as in the HIS application). Every grant is per center and is given either
-- to a user (typeId 1 = User Wise, targetId = dbo.UserMaster.userId) or to a user group
-- (typeId 2 = Group Wise, targetId = dbo.UserGroupMaster.groupId).
--   dbo.UserRoleMapping  : "Roles", the roles the user (or the group's users) can switch into.
--                          The header role list (usp_GetUserRoles) is built from it.
--   dbo.UserMenuMapping  : "Page Access", extra pages on top of the role's Page Mapping.
--                          roleId = the role it applies to, 0 = every role.
--   dbo.UserRightMaster  : the user rights that can be granted.
--   dbo.UserRightMapping : "User Rights", roleId as above (0 = every role).
-- Seeds (only while the tables are empty): every user keeps the roles they could pick before
-- (the active roles of each center they are active in), the user rights catalogue and the
-- dummy grant the frontend had (rights 1-5 for user 1 in center 1).
-- Safe to run more than once.

IF OBJECT_ID('dbo.UserRoleMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserRoleMapping
    (
        userRoleMappingId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserRoleMapping PRIMARY KEY,
        centerId          INT              NOT NULL
            CONSTRAINT FK_UserRoleMapping_center REFERENCES dbo.CenterMaster (centerId),
        typeId            TINYINT          NOT NULL
            CONSTRAINT CK_UserRoleMapping_typeId CHECK (typeId IN (1, 2)),
        targetId          INT              NOT NULL,
        roleId            INT              NOT NULL
            CONSTRAINT FK_UserRoleMapping_role REFERENCES dbo.RoleMaster (roleId),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserRoleMapping_createdOn DEFAULT (SYSDATETIME()),
        uniqueId          UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserRoleMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserRoleMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserRoleMapping_grant UNIQUE (centerId, typeId, targetId, roleId)
    );
END
GO

IF OBJECT_ID('dbo.UserMenuMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserMenuMapping
    (
        userMenuMappingId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserMenuMapping PRIMARY KEY,
        centerId          INT              NOT NULL
            CONSTRAINT FK_UserMenuMapping_center REFERENCES dbo.CenterMaster (centerId),
        typeId            TINYINT          NOT NULL
            CONSTRAINT CK_UserMenuMapping_typeId CHECK (typeId IN (1, 2)),
        targetId          INT              NOT NULL,
        roleId            INT              NOT NULL,   -- 0 = every role
        subMenuId         INT              NOT NULL
            CONSTRAINT FK_UserMenuMapping_subMenu REFERENCES dbo.NavigationSubMenuMaster (subMenuId),
        createdBy         VARCHAR(50)      NULL,
        createdOn         DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserMenuMapping_createdOn DEFAULT (SYSDATETIME()),
        uniqueId          UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserMenuMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserMenuMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserMenuMapping_grant UNIQUE (centerId, typeId, targetId, roleId, subMenuId)
    );
END
GO

IF OBJECT_ID('dbo.UserRightMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserRightMaster
    (
        userRightId   INT              NOT NULL
            CONSTRAINT PK_UserRightMaster PRIMARY KEY,
        userRightName VARCHAR(100)     NOT NULL,
        description   VARCHAR(250)     NULL,
        isActive      BIT              NOT NULL
            CONSTRAINT DF_UserRightMaster_isActive DEFAULT (1),
        createdOn     DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserRightMaster_createdOn DEFAULT (SYSDATETIME()),
        uniqueId      UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserRightMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserRightMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserRightMaster_name UNIQUE (userRightName)
    );
END
GO

MERGE dbo.UserRightMaster AS t
USING (VALUES
    (1, 'Collect Sample From Pathology Result Entry',
        'Allows marking a sample as collected from the result entry screen.'),
    (2, 'Perform Case Billing For IPD Patient',
        'Allows creating case (package) bills for admitted patients.'),
    (3, 'Collect IPD Advance Amount During IPD Billing',
        'Allows taking an advance payment while billing an IPD patient.'),
    (4, 'Update Bill After Discharge',
        'Allows editing a bill after the patient has been discharged.'),
    (5, 'Force Add Service to Package',
        'Allows adding a service to a package even if it is not part of it.'),
    (6, 'Edit Store Item Master',
        'Allows editing items in the store item master.'),
    (7, 'Sell Narcotic Drugs',
        'Allows selling drugs marked as narcotic from pharmacy.')
) AS s (userRightId, userRightName, description)
ON t.userRightId = s.userRightId
WHEN MATCHED THEN UPDATE SET userRightName = s.userRightName, description = s.description
WHEN NOT MATCHED THEN
    INSERT (userRightId, userRightName, description) VALUES (s.userRightId, s.userRightName, s.description);
GO

IF OBJECT_ID('dbo.UserRightMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserRightMapping
    (
        userRightMappingId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserRightMapping PRIMARY KEY,
        centerId           INT              NOT NULL
            CONSTRAINT FK_UserRightMapping_center REFERENCES dbo.CenterMaster (centerId),
        typeId             TINYINT          NOT NULL
            CONSTRAINT CK_UserRightMapping_typeId CHECK (typeId IN (1, 2)),
        targetId           INT              NOT NULL,
        roleId             INT              NOT NULL,   -- 0 = every role
        userRightId        INT              NOT NULL
            CONSTRAINT FK_UserRightMapping_right REFERENCES dbo.UserRightMaster (userRightId),
        createdBy          VARCHAR(50)      NULL,
        createdOn          DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserRightMapping_createdOn DEFAULT (SYSDATETIME()),
        uniqueId           UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserRightMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserRightMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserRightMapping_grant UNIQUE (centerId, typeId, targetId, roleId, userRightId)
    );
END
GO

-- every user keeps the roles they could pick before: the active roles of each center they work in
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoleMapping)
BEGIN
    INSERT INTO dbo.UserRoleMapping (centerId, typeId, targetId, roleId, createdBy)
    SELECT DISTINCT c.centerId, 1, u.userId, r.roleId, 'system'
    FROM dbo.UserMaster u
    CROSS APPLY STRING_SPLIT(ISNULL(u.activeInCenters, ''), ',') uc
    JOIN dbo.CenterMaster c ON c.centerId = TRY_CAST(LTRIM(RTRIM(uc.value)) AS INT)
    JOIN dbo.RoleMaster r
      ON r.isActive = 1
     AND (r.centerId = c.centerId
          OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(r.mappingCenters, ''), ',') x
                     WHERE TRY_CAST(x.value AS INT) = c.centerId));
END
GO

-- the dummy grant the frontend had: user rights 1-5 for user 1 in center 1, every role
IF NOT EXISTS (SELECT 1 FROM dbo.UserRightMapping)
   AND EXISTS (SELECT 1 FROM dbo.UserMaster WHERE userId = 1)
   AND EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = 1)
BEGIN
    INSERT INTO dbo.UserRightMapping (centerId, typeId, targetId, roleId, userRightId, createdBy)
    SELECT 1, 1, 1, 0, userRightId, 'system'
    FROM dbo.UserRightMaster WHERE userRightId BETWEEN 1 AND 5;
END
GO
