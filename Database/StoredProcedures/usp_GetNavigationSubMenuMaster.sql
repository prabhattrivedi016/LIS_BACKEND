CREATE OR ALTER PROCEDURE dbo.usp_GetNavigationSubMenuMaster
    @SubMenuId INT = NULL,  -- one sub menu
    @TabId     INT = NULL,  -- that tab's sub menus
    @IsActive  BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- every sub menu in Tab Ordering, then SubMenu Ordering order (Navigation Pane)
    SELECT sm.subMenuId, sm.tabId, t.tabName, t.iconClass AS tabIconClass,
           sm.subMenuName, sm.url, sm.sequenceNo,
           CAST(sm.isActive AS INT) AS isActive,
           sm.createdBy, sm.createdOn, sm.lastModifiedBy, sm.lastModifiedOn, sm.ipAddress, sm.uniqueId
    FROM dbo.NavigationSubMenuMaster sm
    JOIN dbo.NavigationTabMaster t ON t.tabId = sm.tabId
    WHERE (@SubMenuId IS NULL OR sm.subMenuId = @SubMenuId)
      AND (@TabId IS NULL OR sm.tabId = @TabId)
      AND (@IsActive IS NULL OR sm.isActive = @IsActive)
    ORDER BY t.sequenceNo, t.tabId, sm.sequenceNo, sm.subMenuId
    OPTION (RECOMPILE);
END
