CREATE OR ALTER PROCEDURE dbo.usp_UpdateNavigationSubMenuSequenceNo
    @TabId      INT,                   -- the tab whose sub menus are ordered
    @SubMenuIds VARCHAR(MAX),          -- its sub menu ids in the new order, comma separated
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result
        Result  1 = saved (sequenceNo = position in the list, starting at 1)
        Result -1 = tabId is not an existing tab
        Result -2 = the list is empty, repeats a sub menu or has an id that is not a sub menu of the tab
    */
    IF NOT EXISTS (SELECT 1 FROM dbo.NavigationTabMaster WHERE tabId = @TabId)
    BEGIN
        SELECT -1 AS Result;
        RETURN;
    END

    SET @SubMenuIds = REPLACE(ISNULL(@SubMenuIds, ''), ' ', '');
    DECLARE @Ids TABLE (subMenuId INT NULL, sequenceNo INT NOT NULL);

    IF @SubMenuIds = '' OR @SubMenuIds LIKE '%[^0-9,]%' OR @SubMenuIds LIKE '%,,%'
       OR @SubMenuIds LIKE ',%' OR @SubMenuIds LIKE '%,'
    BEGIN
        SELECT -2 AS Result;
        RETURN;
    END

    INSERT INTO @Ids (subMenuId, sequenceNo)
    SELECT TRY_CAST(value AS INT), CAST([key] AS INT) + 1
    FROM OPENJSON('[' + @SubMenuIds + ']');

    IF EXISTS (SELECT subMenuId FROM @Ids GROUP BY subMenuId HAVING COUNT(*) > 1)
       OR EXISTS (SELECT 1 FROM @Ids i
                  WHERE NOT EXISTS (SELECT 1 FROM dbo.NavigationSubMenuMaster s
                                    WHERE s.subMenuId = i.subMenuId AND s.tabId = @TabId))
    BEGIN
        SELECT -2 AS Result;
        RETURN;
    END

    UPDATE s SET
        sequenceNo     = i.sequenceNo,
        lastModifiedBy = @ModifiedBy,
        lastModifiedOn = SYSDATETIME()
    FROM dbo.NavigationSubMenuMaster s
    JOIN @Ids i ON i.subMenuId = s.subMenuId;

    SELECT 1 AS Result;
END
