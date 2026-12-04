CREATE OR ALTER PROCEDURE dbo.usp_UpdateNavigationTabSequenceNo
    @TabIds     VARCHAR(MAX),          -- every tab id in the new order, comma separated
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result
        Result  1 = saved (sequenceNo = position in the list, starting at 1)
        Result -1 = the list is empty, repeats a tab or has an id that is not a tab
    */
    SET @TabIds = REPLACE(ISNULL(@TabIds, ''), ' ', '');
    DECLARE @Ids TABLE (tabId INT NULL, sequenceNo INT NOT NULL);

    IF @TabIds = '' OR @TabIds LIKE '%[^0-9,]%' OR @TabIds LIKE '%,,%'
       OR @TabIds LIKE ',%' OR @TabIds LIKE '%,'
    BEGIN
        SELECT -1 AS Result;
        RETURN;
    END

    INSERT INTO @Ids (tabId, sequenceNo)
    SELECT TRY_CAST(value AS INT), CAST([key] AS INT) + 1
    FROM OPENJSON('[' + @TabIds + ']');

    IF EXISTS (SELECT tabId FROM @Ids GROUP BY tabId HAVING COUNT(*) > 1)
       OR EXISTS (SELECT 1 FROM @Ids i
                  WHERE NOT EXISTS (SELECT 1 FROM dbo.NavigationTabMaster t WHERE t.tabId = i.tabId))
    BEGIN
        SELECT -1 AS Result;
        RETURN;
    END

    UPDATE t SET
        sequenceNo     = i.sequenceNo,
        lastModifiedBy = @ModifiedBy,
        lastModifiedOn = SYSDATETIME()
    FROM dbo.NavigationTabMaster t
    JOIN @Ids i ON i.tabId = t.tabId;

    SELECT 1 AS Result;
END
