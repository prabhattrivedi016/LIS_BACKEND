CREATE OR ALTER PROCEDURE dbo.usp_GetUserTabAndSubMenuMapping
    @UserId   INT,   -- the logged-in user (access token)
    @CenterId INT,   -- the branch the user works in
    @RoleId   INT    -- the role the user works as
AS
BEGIN
    SET NOCOUNT ON;

    -- the sidebar of the user (see dbo.fn_UserNavigationPages); three result sets
    DECLARE @Pages TABLE (subMenuId INT PRIMARY KEY);
    INSERT INTO @Pages (subMenuId)
    SELECT subMenuId FROM dbo.fn_UserNavigationPages(@UserId, @CenterId, @RoleId);

    -- 1. tabs that have at least one of those pages, in Tab Ordering order
    SELECT t.tabId, t.tabName, t.iconClass
    FROM dbo.NavigationTabMaster t
    WHERE EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster sm
                  JOIN @Pages p ON p.subMenuId = sm.subMenuId
                  WHERE sm.tabId = t.tabId)
    ORDER BY t.sequenceNo, t.tabId;

    -- 2. the pages, in SubMenu Ordering order
    SELECT sm.subMenuId, sm.subMenuName, sm.url, sm.tabId
    FROM dbo.NavigationSubMenuMaster sm
    JOIN @Pages p ON p.subMenuId = sm.subMenuId
    JOIN dbo.NavigationTabMaster t ON t.tabId = sm.tabId
    ORDER BY t.sequenceNo, t.tabId, sm.sequenceNo, sm.subMenuId;

    -- 3. the user's Quick Links for the branch and role (still allowed), in the order marked
    SELECT sm.subMenuId, sm.subMenuName, sm.url, sm.tabId
    FROM dbo.UserFavoriteSubMenu f
    JOIN @Pages p ON p.subMenuId = f.subMenuId
    JOIN dbo.NavigationSubMenuMaster sm ON sm.subMenuId = f.subMenuId
    WHERE f.userId = @UserId AND f.centerId = @CenterId AND f.roleId = @RoleId
    ORDER BY f.sequenceNo, f.favoriteId;
END
