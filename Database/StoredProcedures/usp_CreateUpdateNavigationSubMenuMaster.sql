CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateNavigationSubMenuMaster
    @SubMenuId   INT          = 0,     -- 0 = create, > 0 = update that sub menu
    @TabId       INT,
    @SubMenuName VARCHAR(50),
    @Url         VARCHAR(100),         -- the page's route as the browser shows it, e.g. "/centerMaster"
    @IsActive    BIT          = 1,
    @ModifiedBy  VARCHAR(50)  = NULL,  -- logged-in userName (createdBy / lastModifiedBy)
    @IpAddress   VARCHAR(45)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SubMenuId
        Result  1 = created (added as the last sub menu of its tab)
        Result  2 = updated (moved to another tab = added as its last sub menu)
        Result -1 = sub menu not found (update case)
        Result -2 = subMenuName already used in the tab
        Result -3 = tabId is not an existing tab
        Result -4 = url already used by another sub menu
    */
    DECLARE @Result INT, @OldTabId INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @SubMenuId <> 0
            SELECT @OldTabId = tabId FROM dbo.NavigationSubMenuMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE subMenuId = @SubMenuId;

        IF @SubMenuId <> 0 AND @OldTabId IS NULL
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.NavigationTabMaster WHERE tabId = @TabId)
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE tabId = @TabId AND subMenuName = @SubMenuName AND subMenuId <> @SubMenuId)
            SET @Result = -2;
        ELSE IF EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE url = @Url AND subMenuId <> @SubMenuId)
            SET @Result = -4;
        ELSE IF @SubMenuId = 0
        BEGIN
            INSERT INTO dbo.NavigationSubMenuMaster
                (tabId, subMenuName, url, sequenceNo, isActive, createdBy, ipAddress)
            VALUES
                (@TabId, @SubMenuName, @Url,
                 (SELECT ISNULL(MAX(sequenceNo), 0) + 1 FROM dbo.NavigationSubMenuMaster WHERE tabId = @TabId),
                 @IsActive, @ModifiedBy, @IpAddress);

            SET @SubMenuId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.NavigationSubMenuMaster SET
                tabId          = @TabId,
                sequenceNo     = CASE WHEN @TabId = @OldTabId THEN sequenceNo
                                      ELSE (SELECT ISNULL(MAX(sequenceNo), 0) + 1
                                            FROM dbo.NavigationSubMenuMaster WHERE tabId = @TabId) END,
                subMenuName    = @SubMenuName,
                url            = @Url,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME(),
                ipAddress      = @IpAddress
            WHERE subMenuId = @SubMenuId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @SubMenuId AS SubMenuId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
