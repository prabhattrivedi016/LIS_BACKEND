CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateReferDoctorMaster
    @ReferDoctorId INT          = 0,     -- 0 = create, > 0 = update that refer doctor
    @CenterId      INT,                  -- the center it belongs to (kept on update)
    @TitleId       INT,                  -- dbo.PickListMaster id (name 'title')
    @DoctorName    VARCHAR(100),
    @Contact       VARCHAR(10)  = NULL,
    @ClinicName    VARCHAR(150) = NULL,
    @Address       VARCHAR(250) = NULL,
    @ProId         INT          = NULL,  -- dbo.ProMaster id of the same center (NULL = none)
    @IsActive      BIT          = 1,
    @ModifiedBy    VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, ReferDoctorId
        Result  1 = created   (ReferDoctorId = new id)
        Result  2 = updated
        Result -1 = refer doctor not found (update case)
        Result -2 = centerId is not an existing center
        Result -3 = titleId is not a value of the title pick list
        Result -4 = proId is not a PRO of the refer doctor's center
        Result -5 = another refer doctor of the same center has this doctorName and contact
                    (no contact counts as a value: two "no contact" doctors with one name clash)
    */
    DECLARE @Result INT;
    DECLARE @Title VARCHAR(20), @ProName VARCHAR(100);

    BEGIN TRY
        BEGIN TRAN;

        -- on update the refer doctor keeps its own center
        IF @ReferDoctorId <> 0
            SELECT @CenterId = centerId FROM dbo.ReferDoctorMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE referDoctorId = @ReferDoctorId;

        IF @ReferDoctorId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE
        BEGIN
            SELECT @Title = value FROM dbo.PickListMaster WHERE id = @TitleId AND name = 'title';
            SELECT @ProName = proName FROM dbo.ProMaster WHERE proId = @ProId AND centerId = @CenterId;

            IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
                SET @Result = -2;
            ELSE IF @Title IS NULL
                SET @Result = -3;
            ELSE IF @ProId IS NOT NULL AND @ProName IS NULL
                SET @Result = -4;
            ELSE IF EXISTS (SELECT 1 FROM dbo.ReferDoctorMaster WITH (UPDLOCK, HOLDLOCK)
                            WHERE centerId = @CenterId
                              AND doctorName = @DoctorName
                              AND ISNULL(contact, '') = ISNULL(@Contact, '')
                              AND referDoctorId <> @ReferDoctorId)
                SET @Result = -5;
            ELSE IF @ReferDoctorId = 0
            BEGIN
                INSERT INTO dbo.ReferDoctorMaster
                    (centerId, titleId, title, doctorName, contact, clinicName, address,
                     proId, proName, isActive, createdBy)
                VALUES
                    (@CenterId, @TitleId, @Title, @DoctorName, @Contact, @ClinicName, @Address,
                     @ProId, @ProName, @IsActive, @ModifiedBy);

                SET @ReferDoctorId = CAST(SCOPE_IDENTITY() AS INT);
                SET @Result = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.ReferDoctorMaster SET
                    titleId        = @TitleId,
                    title          = @Title,
                    doctorName     = @DoctorName,
                    contact        = @Contact,
                    clinicName     = @ClinicName,
                    address        = @Address,
                    proId          = @ProId,
                    proName        = @ProName,
                    isActive       = @IsActive,
                    lastModifiedBy = @ModifiedBy,
                    lastModifiedOn = SYSDATETIME()
                WHERE referDoctorId = @ReferDoctorId;

                SET @Result = 2;
            END
        END

        COMMIT;

        SELECT @Result AS Result, @ReferDoctorId AS ReferDoctorId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
