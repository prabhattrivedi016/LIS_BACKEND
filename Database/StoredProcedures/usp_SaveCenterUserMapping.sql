CREATE OR ALTER PROCEDURE dbo.usp_SaveCenterUserMapping
    @CenterId   INT,
    @UserIds    VARCHAR(MAX),        -- the users who can log in to the center after the save ('' = none)
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Center Configuration > Users: adds the center to dbo.UserMaster.activeInCenters of the listed users
      and removes it from every other user. Returns one row: Result, MappedCount
        Result  1 = saved
        Result -1 = the center does not exist
        Result -2 = userIds has an id that is not a user
    */
    DECLARE @Ids TABLE (userId INT NULL);
    INSERT INTO @Ids (userId)
    SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(ISNULL(@UserIds, ''), ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
    BEGIN
        SELECT -1 AS Result, 0 AS MappedCount;
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM @Ids i
               WHERE i.userId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.UserMaster u WHERE u.UserId = i.userId))
    BEGIN
        SELECT -2 AS Result, 0 AS MappedCount;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRAN;

        -- rebuild each user's list: every center but this one, plus this one when listed
        UPDATE u SET
            ActiveInCenters = NULLIF(STUFF((
                SELECT ',' + CAST(c.centerId AS VARCHAR(10))
                FROM (
                    SELECT TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) AS centerId
                    FROM STRING_SPLIT(ISNULL(u.ActiveInCenters, ''), ',') s
                    WHERE TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) IS NOT NULL
                      AND TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) <> @CenterId
                    UNION
                    SELECT @CenterId WHERE u.UserId IN (SELECT userId FROM @Ids)
                ) c
                ORDER BY c.centerId
                FOR XML PATH('')), 1, 1, ''), ''),
            LastModifiedBy = @ModifiedBy,
            LastModifiedOn = SYSDATETIME()
        FROM dbo.UserMaster u
        WHERE u.UserId IN (SELECT userId FROM @Ids)
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(u.ActiveInCenters, ''), ',') s
                      WHERE TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) = @CenterId);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH

    SELECT 1 AS Result, (SELECT COUNT(*) FROM @Ids) AS MappedCount;
END
