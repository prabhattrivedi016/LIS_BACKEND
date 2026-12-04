CREATE OR ALTER PROCEDURE dbo.usp_SavePrintHeaderFooter
    @HeaderId INT = 0, @CenterId INT, @RoleId INT, @TypeId INT, @IsHeader BIT,
    @HeaderBody NVARCHAR(MAX), @IsActive BIT = 1, @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    /*
      One row per center + role + type + header/footer: saving a combination that exists updates it (as in HIS).
      Returns Result, Id:  1 created, 2 updated, -1 not found (headerId), -2 another row has the combination,
      -3 unknown center / role, -4 typeId not 1-4
    */
    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @Existing INT = (SELECT headerId FROM dbo.PrintHeaderFooterMaster WITH (UPDLOCK, HOLDLOCK)
                                 WHERE centerId = @CenterId AND roleId = @RoleId AND typeId = @TypeId AND isHeader = @IsHeader);
        IF @HeaderId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.PrintHeaderFooterMaster WHERE headerId = @HeaderId)
            SET @Result = -1;
        ELSE IF (@CenterId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)) OR (@RoleId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.RoleMaster WHERE roleId = @RoleId))
            SET @Result = -3;
        ELSE IF @TypeId NOT BETWEEN 1 AND 4
            SET @Result = -4;
        ELSE IF @HeaderId <> 0 AND @Existing IS NOT NULL AND @Existing <> @HeaderId
            SET @Result = -2;
        ELSE
        BEGIN
            IF @HeaderId = 0 SET @HeaderId = ISNULL(@Existing, 0);
            IF @HeaderId = 0
            BEGIN
                INSERT INTO dbo.PrintHeaderFooterMaster (centerId, roleId, typeId, isHeader, headerBody, isActive, createdBy)
                VALUES (@CenterId, @RoleId, @TypeId, @IsHeader, @HeaderBody, @IsActive, @ModifiedBy);
                SET @HeaderId = CAST(SCOPE_IDENTITY() AS INT);
                SET @Result = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.PrintHeaderFooterMaster SET centerId = @CenterId, roleId = @RoleId, typeId = @TypeId,
                    isHeader = @IsHeader, headerBody = @HeaderBody, isActive = @IsActive,
                    lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
                WHERE headerId = @HeaderId;
                SET @Result = 2;
            END
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, @HeaderId AS Id;
END
