-- dbo.UserGroupMaster: user groups of a center (User Group screen).
--   centerId  = the center (branch) the group belongs to; groupName is unique within it.
-- dbo.UserGroupUserMapping: the users mapped to a group (one row per group + user).
--   createdBy / lastModifiedBy = userName of the logged-in user (from the access token).
-- Safe to run more than once.

IF OBJECT_ID('dbo.UserGroupMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserGroupMaster
    (
        groupId        INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserGroupMaster PRIMARY KEY,
        centerId       INT              NOT NULL,
        groupName      VARCHAR(50)      NOT NULL,
        isActive       BIT              NOT NULL
            CONSTRAINT DF_UserGroupMaster_isActive DEFAULT (1),
        createdBy      VARCHAR(50)      NULL,
        createdOn      DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserGroupMaster_createdOn DEFAULT (SYSDATETIME()),
        lastModifiedBy VARCHAR(50)      NULL,
        lastModifiedOn DATETIME2(0)     NULL,
        uniqueId       UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserGroupMaster_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserGroupMaster_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserGroupMaster_center_groupName UNIQUE (centerId, groupName)
    );
END
GO

IF OBJECT_ID('dbo.UserGroupUserMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserGroupUserMapping
    (
        mappingId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserGroupUserMapping PRIMARY KEY,
        groupId   INT              NOT NULL
            CONSTRAINT FK_UserGroupUserMapping_group
                REFERENCES dbo.UserGroupMaster (groupId),
        userId    INT              NOT NULL
            CONSTRAINT FK_UserGroupUserMapping_user
                REFERENCES dbo.UserMaster (UserId),
        createdBy VARCHAR(50)      NULL,
        createdOn DATETIME2(0)     NOT NULL
            CONSTRAINT DF_UserGroupUserMapping_createdOn DEFAULT (SYSDATETIME()),
        uniqueId  UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT DF_UserGroupUserMapping_uniqueId DEFAULT (NEWID()),
        CONSTRAINT UQ_UserGroupUserMapping_uniqueId UNIQUE (uniqueId),
        CONSTRAINT UQ_UserGroupUserMapping_group_user UNIQUE (groupId, userId)
    );
END
GO
