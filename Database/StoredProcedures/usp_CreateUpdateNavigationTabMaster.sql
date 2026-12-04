CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateNavigationTabMaster
    @TabId      INT          = 0,     -- 0 = create, > 0 = update that tab
    @TabName    VARCHAR(30),
    @FaIconId   INT,                  -- dbo.NavigationIconMaster (its class is copied)
    @IsActive   BIT          = 1,
    @ModifiedBy VARCHAR(50)  = NULL,  -- logged-in userName (createdBy / lastModifiedBy)
    @IpAddress  VARCHAR(45)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, TabId
        Result  1 = created (added as the last tab)
        Result  2 = updated
        Result -1 = tab not found (update case)
        Result -2 = tabName already used by another tab
        Result -3 = faIconId is not an active icon
    */
    DECLARE @Result INT;
    DECLARE @IconClass VARCHAR(100) =
        (SELECT iconClass FROM dbo.NavigationIconMaster WHERE faIconId = @FaIconId AND isActive = 1);

    BEGIN TRY
        BEGIN TRAN;

        IF @TabId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.NavigationTabMaster WITH (UPDLOCK, HOLDLOCK)
                                       WHERE tabId = @TabId)
            SET @Result = -1;
        ELSE IF @IconClass IS NULL
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.NavigationTabMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE tabName = @TabName AND tabId <> @TabId)
            SET @Result = -2;
        ELSE IF @TabId = 0
        BEGIN
            INSERT INTO dbo.NavigationTabMaster
                (tabName, faIconId, iconClass, sequenceNo, isActive, createdBy, ipAddress)
            VALUES
                (@TabName, @FaIconId, @IconClass,
                 (SELECT ISNULL(MAX(sequenceNo), 0) + 1 FROM dbo.NavigationTabMaster),
                 @IsActive, @ModifiedBy, @IpAddress);

            SET @TabId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.NavigationTabMaster SET
                tabName        = @TabName,
                faIconId       = @FaIconId,
                iconClass      = @IconClass,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME(),
                ipAddress      = @IpAddress
            WHERE tabId = @TabId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @TabId AS TabId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
