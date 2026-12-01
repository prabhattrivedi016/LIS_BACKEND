CREATE OR ALTER PROCEDURE dbo.usp_SaveUserCenterMapping
    @UserId    INT,
    @CenterIds VARCHAR(MAX)   -- comma separated center ids, e.g. '1,2,5'. Empty = remove all.
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Replaces the user's center list. Returns one row: Result, MappedCount
        Result  1 = saved
        Result -1 = user not found
        Result -2 = one or more center ids do not exist
    */
    DECLARE @Centers TABLE (CenterId INT PRIMARY KEY);
    INSERT INTO @Centers (CenterId)
    SELECT DISTINCT TRY_CAST(value AS INT)
    FROM STRING_SPLIT(ISNULL(@CenterIds, ''), ',')
    WHERE TRY_CAST(value AS INT) IS NOT NULL;

    IF NOT EXISTS (SELECT 1 FROM dbo.UserMaster WHERE UserId = @UserId)
    BEGIN
        SELECT -1 AS Result, 0 AS MappedCount;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM @Centers c
               WHERE NOT EXISTS (SELECT 1 FROM dbo.CenterMaster cm WHERE cm.centerId = c.CenterId))
    BEGIN
        SELECT -2 AS Result, 0 AS MappedCount;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRAN;

        DELETE m FROM dbo.UserCenterMapping m
        WHERE m.UserId = @UserId
          AND NOT EXISTS (SELECT 1 FROM @Centers c WHERE c.CenterId = m.CenterId);

        INSERT INTO dbo.UserCenterMapping (UserId, CenterId)
        SELECT @UserId, c.CenterId
        FROM @Centers c
        WHERE NOT EXISTS (SELECT 1 FROM dbo.UserCenterMapping m
                          WHERE m.UserId = @UserId AND m.CenterId = c.CenterId);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH

    SELECT 1 AS Result, (SELECT COUNT(*) FROM @Centers) AS MappedCount;
END
