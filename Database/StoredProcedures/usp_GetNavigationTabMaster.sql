CREATE OR ALTER PROCEDURE dbo.usp_GetNavigationTabMaster
    @TabId    INT = NULL,  -- one tab
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- every tab in Tab Ordering order (Navigation Pane)
    SELECT t.tabId, t.tabName, t.faIconId, i.iconName, t.iconClass, t.sequenceNo,
           CAST(t.isActive AS INT) AS isActive,
           t.createdBy, t.createdOn, t.lastModifiedBy, t.lastModifiedOn, t.ipAddress, t.uniqueId
    FROM dbo.NavigationTabMaster t
    LEFT JOIN dbo.NavigationIconMaster i ON i.faIconId = t.faIconId
    WHERE (@TabId IS NULL OR t.tabId = @TabId)
      AND (@IsActive IS NULL OR t.isActive = @IsActive)
    ORDER BY t.sequenceNo, t.tabId
    OPTION (RECOMPILE);
END
