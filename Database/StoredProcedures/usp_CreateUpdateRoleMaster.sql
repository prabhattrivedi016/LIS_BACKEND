CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateRoleMaster
    @RoleId         INT           = 0,     -- 0 = create, > 0 = update that role
    @CenterId       INT,                   -- dbo.CenterMaster.centerId the role is created in
    @RoleName       VARCHAR(50),
    @MappingCenters VARCHAR(1000) = NULL,  -- dbo.CenterMaster ids the role is active in, e.g. '1,4'
    @FaIconId       INT,                   -- dbo.FaIconMaster.faIconId (active)
    @IsActive       BIT           = 1,
    @ModifiedBy     VARCHAR(50)   = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, RoleId
        Result  1 = created   (RoleId = new id)
        Result  2 = updated
        Result -1 = role not found (update case)
        Result -2 = roleName already used by another role
        Result -3 = centerId is not an existing center
        Result -4 = faIconId is not an active icon
        Result -5 = mappingCenters has a center id that does not exist
    */
    DECLARE @Result INT;
    DECLARE @FaIconName VARCHAR(50), @FaIconClass VARCHAR(100);

    SELECT @FaIconName = faIconName, @FaIconClass = faIconClass
    FROM dbo.FaIconMaster
    WHERE faIconId = @FaIconId AND isActive = 1;

    BEGIN TRY
        BEGIN TRAN;

        IF @RoleId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.RoleMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE roleId = @RoleId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF @FaIconClass IS NULL
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(@MappingCenters, ''), ',') s
                        WHERE LTRIM(RTRIM(s.value)) <> ''
                          AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster c
                                          WHERE c.centerId = TRY_CAST(s.value AS INT)))
            SET @Result = -5;
        ELSE IF EXISTS (SELECT 1 FROM dbo.RoleMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE roleName = @RoleName AND roleId <> @RoleId)
            SET @Result = -2;
        ELSE IF @RoleId = 0
        BEGIN
            INSERT INTO dbo.RoleMaster
                (centerId, roleName, mappingCenters, isActive,
                 faIconId, faIconName, faIconClass, createdBy)
            VALUES
                (@CenterId, @RoleName, @MappingCenters, @IsActive,
                 @FaIconId, @FaIconName, @FaIconClass, @ModifiedBy);

            SET @RoleId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            -- centerId stays the center the role was created in
            UPDATE dbo.RoleMaster SET
                roleName       = @RoleName,
                mappingCenters = @MappingCenters,
                isActive       = @IsActive,
                faIconId       = @FaIconId,
                faIconName     = @FaIconName,
                faIconClass    = @FaIconClass,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE roleId = @RoleId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @RoleId AS RoleId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
