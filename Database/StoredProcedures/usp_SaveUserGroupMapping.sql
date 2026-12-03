CREATE OR ALTER PROCEDURE dbo.usp_SaveUserGroupMapping
    @GroupId    INT,
    @UserIds    VARCHAR(MAX) = NULL,  -- the group's users after the save, e.g. '1,4' (NULL / '' = none)
    @ModifiedBy VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Replaces the group's mapped users with @UserIds.
      Returns one row: Result, GroupId
        Result  1 = saved
        Result -1 = group not found
        Result -2 = @UserIds has a user id that does not exist
    */
    DECLARE @Result INT;
    DECLARE @Ids TABLE (userId INT NULL);  -- NULL = an id that is not a number (-2)

    INSERT INTO @Ids (userId)
    SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
    FROM STRING_SPLIT(ISNULL(@UserIds, ''), ',') s
    WHERE LTRIM(RTRIM(s.value)) <> '';

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.UserGroupMaster WITH (UPDLOCK, HOLDLOCK)
                       WHERE groupId = @GroupId)
            SET @Result = -1;
        ELSE IF EXISTS (SELECT 1 FROM @Ids i
                        WHERE i.userId IS NULL
                           OR NOT EXISTS (SELECT 1 FROM dbo.UserMaster u WHERE u.UserId = i.userId))
            SET @Result = -2;
        ELSE
        BEGIN
            DELETE m FROM dbo.UserGroupUserMapping m
            WHERE m.groupId = @GroupId
              AND NOT EXISTS (SELECT 1 FROM @Ids i WHERE i.userId = m.userId);

            INSERT INTO dbo.UserGroupUserMapping (groupId, userId, createdBy)
            SELECT @GroupId, i.userId, @ModifiedBy
            FROM @Ids i
            WHERE NOT EXISTS (SELECT 1 FROM dbo.UserGroupUserMapping m
                              WHERE m.groupId = @GroupId AND m.userId = i.userId);

            UPDATE dbo.UserGroupMaster SET
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE groupId = @GroupId;

            SET @Result = 1;
        END

        COMMIT;

        SELECT @Result AS Result, @GroupId AS GroupId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
