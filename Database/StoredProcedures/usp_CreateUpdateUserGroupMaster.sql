CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateUserGroupMaster
    @GroupId    INT          = 0,     -- 0 = create, > 0 = update that group
    @CenterId   INT,                  -- the center the group belongs to (kept on update)
    @GroupName  VARCHAR(50),
    @IsActive   BIT          = 1,
    @ModifiedBy VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, GroupId
        Result  1 = created   (GroupId = new id)
        Result  2 = updated
        Result -1 = group not found (update case)
        Result -2 = groupName already used by another group of the same center
        Result -3 = centerId is not an existing center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the group keeps its own center
        IF @GroupId <> 0
            SELECT @CenterId = centerId FROM dbo.UserGroupMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE groupId = @GroupId;

        IF @GroupId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.UserGroupMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND groupName = @GroupName AND groupId <> @GroupId)
            SET @Result = -2;
        ELSE IF @GroupId = 0
        BEGIN
            INSERT INTO dbo.UserGroupMaster (centerId, groupName, isActive, createdBy)
            VALUES (@CenterId, @GroupName, @IsActive, @ModifiedBy);

            SET @GroupId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.UserGroupMaster SET
                groupName      = @GroupName,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE groupId = @GroupId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @GroupId AS GroupId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
