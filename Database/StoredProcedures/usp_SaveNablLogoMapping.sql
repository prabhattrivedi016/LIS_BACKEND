CREATE OR ALTER PROCEDURE dbo.usp_SaveNablLogoMapping
    @NablId INT = 0, @CenterId INT, @DepartmentId INT, @InvestigationId INT, @UseDefaultLogo BIT = 1,
    @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    /*
      One row per center + department + investigation (0 = all tests): saving a combination that exists updates it.
      Returns Result, Id:  1 created, 2 updated, -1 not found, -2 another row has the combination,
      -3 unknown center, -4 unknown department, -5 the investigation is not a test of the department
    */
    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @Existing INT = (SELECT nablId FROM dbo.NablLogoMapping WITH (UPDLOCK, HOLDLOCK)
                                 WHERE centerId = @CenterId AND departmentId = @DepartmentId AND investigationId = @InvestigationId);
        IF @NablId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.NablLogoMapping WHERE nablId = @NablId)
            SET @Result = -1;
        ELSE IF (@CenterId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId))
            SET @Result = -3;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.DepartmentMaster WHERE departmentId = @DepartmentId)
            SET @Result = -4;
        ELSE IF @InvestigationId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.InvestigationMaster
                                                      WHERE investigationId = @InvestigationId AND departmentId = @DepartmentId)
            SET @Result = -5;
        ELSE IF @NablId <> 0 AND @Existing IS NOT NULL AND @Existing <> @NablId
            SET @Result = -2;
        ELSE
        BEGIN
            IF @NablId = 0 SET @NablId = ISNULL(@Existing, 0);
            IF @NablId = 0
            BEGIN
                INSERT INTO dbo.NablLogoMapping (centerId, departmentId, investigationId, useDefaultLogo, createdBy)
                VALUES (@CenterId, @DepartmentId, @InvestigationId, @UseDefaultLogo, @ModifiedBy);
                SET @NablId = CAST(SCOPE_IDENTITY() AS INT);
                SET @Result = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.NablLogoMapping SET centerId = @CenterId, departmentId = @DepartmentId,
                    investigationId = @InvestigationId, useDefaultLogo = @UseDefaultLogo,
                    lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
                WHERE nablId = @NablId;
                SET @Result = 2;
            END
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, @NablId AS Id;
END
