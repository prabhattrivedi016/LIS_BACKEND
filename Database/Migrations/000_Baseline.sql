-- Baseline: the tables that existed before migration 001 and had no create script,
-- in their current shape, plus the pick-list values the API depends on.
-- On an existing LISDB every block is skipped; on an empty database it creates the tables
-- so the later migrations (001 onward) can run (their guards then skip what is already here).
-- Safe to run more than once.

-- dbo.CenterMaster: home centers and collection centers (homeCenterId = the home center).
IF OBJECT_ID('dbo.CenterMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CenterMaster
    (
        centerId         INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_CenterMaster PRIMARY KEY,
        centerName       VARCHAR(250)     NULL,
        centerCode       VARCHAR(10)      NULL,
        email            VARCHAR(200)     NULL,
        contact          VARCHAR(15)      NULL,
        centerType       INT              NULL,   -- PickListMaster id (centerType)
        activeInBranches VARCHAR(200)     NULL,
        address          VARCHAR(250)     NULL,
        pincode          VARCHAR(10)      NULL,
        isActive         BIT              NULL,
        createdOn        DATETIME2(0)     NOT NULL
            CONSTRAINT DF_CenterMaster_createdOn DEFAULT (SYSDATETIME()),
        updatedOn        DATETIME2(0)     NULL,
        homeCenterId     INT              NULL,
        createdBy        VARCHAR(50)      NULL,
        lastModifiedBy   VARCHAR(50)      NULL,
        uniqueId         UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_CenterMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_CenterMaster_uniqueId UNIQUE (uniqueId)
    );

    CREATE INDEX IX_CenterMaster_createdOn ON dbo.CenterMaster (createdOn);
END
GO

-- dbo.UserMaster: application users (passwords = ASP.NET Core PasswordHasher hashes).
IF OBJECT_ID('dbo.UserMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserMaster
    (
        UserId              INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserMaster PRIMARY KEY,
        Name                NVARCHAR(100)    NOT NULL,
        Gender              VARCHAR(10)      NOT NULL,   -- a gender pick-list value
        Dob                 DATE             NULL,
        Contact             VARCHAR(10)      NULL,
        Email               NVARCHAR(150)    NULL,
        Address             NVARCHAR(250)    NULL,
        IsActive            BIT              NOT NULL
            CONSTRAINT DF_UserMaster_IsActive DEFAULT (1),
        UserName            VARCHAR(50)      NOT NULL,
        PasswordHash        VARCHAR(255)     NOT NULL,
        ProfilePasswordHash VARCHAR(255)     NULL,
        LoginType           INT              NOT NULL,   -- PickListMaster id (loginType)
        CreatedBy           VARCHAR(50)      NULL,
        CreatedOn           DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserMaster_CreatedOn DEFAULT (SYSDATETIME()),
        LastModifiedBy      VARCHAR(50)      NULL,
        LastModifiedOn      DATETIME2(0)     NULL,
        IpAddress           VARCHAR(45)      NULL,
        IsMultiLogin        BIT              NOT NULL
            CONSTRAINT DF_UserMaster_IsMultiLogin DEFAULT (0),
        ActiveInCenters     VARCHAR(200)     NULL,       -- center ids "1,2,3"
        uniqueId            UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserMaster_uniqueId DEFAULT (NEWID()),
        IsContactVerified   BIT              NOT NULL
            CONSTRAINT DF_UserMaster_IsContactVerified DEFAULT (0),
        IsEmailVerified     BIT              NOT NULL
            CONSTRAINT DF_UserMaster_IsEmailVerified DEFAULT (0),
        CONSTRAINT UQ_UserMaster_UserName UNIQUE (UserName),
        CONSTRAINT UQ_UserMaster_uniqueId UNIQUE (uniqueId)
    );
END
GO

-- dbo.PickListMaster: dropdown values (name = list, value = item).
IF OBJECT_ID('dbo.PickListMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PickListMaster
    (
        id       INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_PickListMaster PRIMARY KEY,
        name     VARCHAR(250)     NOT NULL,
        value    VARCHAR(250)     NOT NULL,
        uniqueId UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_PickListMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_PickListMaster_uniqueId UNIQUE (uniqueId)
    );
END
GO

-- dbo.UserFavoriteRoleMaster: a user's favourite roles per center.
IF OBJECT_ID('dbo.UserFavoriteRoleMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserFavoriteRoleMaster
    (
        favoriteRoleId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserFavoriteRoleMaster PRIMARY KEY,
        userId         INT              NOT NULL,
        centerId       INT              NOT NULL,
        roleId         INT              NOT NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserFavoriteRoleMaster_createdOn DEFAULT (SYSDATETIME()),
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserFavoriteRoleMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserFavoriteRoleMaster_user_center_role UNIQUE (userId, centerId, roleId),
        CONSTRAINT UQ_UserFavoriteRoleMaster_uniqueId UNIQUE (uniqueId)
    );
END
GO

-- Pick-list values (each added only if missing). The API looks them up by name + value.
INSERT INTO dbo.PickListMaster (name, value)
SELECT v.name, v.value
FROM (VALUES
    ('centerType',     'Home Center'),
    ('centerType',     'Collection Center'),
    ('loginType',      'withoutOTP'),
    ('loginType',      'withOTP'),
    ('gender',         'Male'),
    ('gender',         'Female'),
    ('gender',         'Other'),
    ('payModeType',    'Cash'),
    ('payModeType',    'Credit'),
    ('payModeType',    'Cheque'),
    ('payModeType',    'Bank Payment'),
    ('payModeType',    'Mobile App'),
    ('payModeType',    'Patient Advance'),
    ('settlementType', 'Direct Settlement'),
    ('settlementType', 'Monthly Settlement'),
    ('settlementType', 'Yearly Settlement'),
    ('title',          'Mr.'),
    ('title',          'Mrs.'),
    ('title',          'Ms.'),
    ('title',          'Miss'),
    ('title',          'Master'),
    ('title',          'Dr.')
) v (name, value)
WHERE NOT EXISTS (SELECT 1 FROM dbo.PickListMaster p WHERE p.name = v.name AND p.value = v.value);
GO
