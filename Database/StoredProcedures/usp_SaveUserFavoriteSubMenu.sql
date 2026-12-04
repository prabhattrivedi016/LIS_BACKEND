CREATE OR ALTER PROCEDURE dbo.usp_SaveUserFavoriteSubMenu
    @UserId     INT,            -- the logged-in user (access token)
    @CenterId   INT,
    @RoleId     INT,
    @SubMenuIds VARCHAR(200)    -- the Quick Links after the save, in order, comma separated ('' = none)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result
        Result  1 = saved (the user's Quick Links for the center + role are replaced)
        Result -1 = more than 5 Quick Links
        Result -2 = a page the user can't open (or not a number)
        Result -3 = the role is not one of the user's roles in the center
    */
    DECLARE @Result INT;

    -- position in the list = the Quick Link order (OPENJSON keeps it: key = index)
    SET @SubMenuIds = REPLACE(ISNULL(@SubMenuIds, ''), ' ', '');
    DECLARE @Ids TABLE (subMenuId INT NULL, sequenceNo INT NOT NULL);
    DECLARE @BadList BIT = CASE WHEN @SubMenuIds LIKE '%[^0-9,]%' OR @SubMenuIds LIKE '%,,%'
                                  OR @SubMenuIds LIKE ',%' OR @SubMenuIds LIKE '%,' THEN 1 ELSE 0 END;
    IF @BadList = 0 AND @SubMenuIds <> ''
        INSERT INTO @Ids (subMenuId, sequenceNo)
        SELECT TRY_CAST(value AS INT), CAST([key] AS INT) + 1
        FROM OPENJSON('[' + @SubMenuIds + ']');

    IF @BadList = 1
        SET @Result = -2;
    ELSE IF NOT EXISTS (SELECT 1 FROM dbo.fn_UserCenterRoles(@UserId, @CenterId) WHERE roleId = @RoleId)
        SET @Result = -3;
    ELSE IF (SELECT COUNT(DISTINCT subMenuId) FROM @Ids) > 5
        SET @Result = -1;
    ELSE IF EXISTS (SELECT 1 FROM @Ids i
                    WHERE i.subMenuId IS NULL
                       OR i.subMenuId NOT IN (SELECT subMenuId
                                              FROM dbo.fn_UserNavigationPages(@UserId, @CenterId, @RoleId)))
        SET @Result = -2;
    ELSE
    BEGIN
        BEGIN TRY
            BEGIN TRAN;

            DELETE FROM dbo.UserFavoriteSubMenu
            WHERE userId = @UserId AND centerId = @CenterId AND roleId = @RoleId;

            INSERT INTO dbo.UserFavoriteSubMenu (userId, centerId, roleId, subMenuId, sequenceNo)
            SELECT @UserId, @CenterId, @RoleId, subMenuId, MIN(sequenceNo)
            FROM @Ids
            GROUP BY subMenuId;

            COMMIT;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK;
            THROW;
        END CATCH

        SET @Result = 1;
    END

    SELECT @Result AS Result;
END
