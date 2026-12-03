CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateDoctorMaster
    @DoctorId            INT           = 0,     -- 0 = create, > 0 = update that doctor
    @CenterId            INT,                   -- center the doctor is created in (kept on update)
    @TitleId             INT,                   -- dbo.PickListMaster id (name 'title')
    @DoctorName          VARCHAR(100),
    @Gender              VARCHAR(10),           -- dbo.PickListMaster value (name 'gender')
    @Dob                 DATE          = NULL,
    @Contact             VARCHAR(10),
    @Email               VARCHAR(150)  = NULL,
    @Address             VARCHAR(250)  = NULL,
    @SpecializationId    INT,
    @DepartmentId        INT,
    @CanApproveLabReport BIT           = 0,
    @IsActive            BIT           = 1,
    @SendReportCopyVia   VARCHAR(500)  = NULL,  -- dbo.SendReportCopyMaster ids, e.g. '1,3'
    @DoctorPhoto         VARCHAR(MAX)  = NULL,  -- base64 data URL (NULL = none)
    @DoctorSignature     VARCHAR(MAX)  = NULL,
    @ActiveInCenters     VARCHAR(1000) = NULL,  -- dbo.CenterMaster ids, e.g. '1,4'
    @IsCreateLogin       BIT           = 0,
    @UserName            VARCHAR(50)   = NULL,
    @PasswordHash        VARCHAR(255)  = NULL,  -- NULL on update = keep the current password
    @ModifiedBy          VARCHAR(50)   = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, DoctorId
        Result   1 = created   (DoctorId = new id)
        Result   2 = updated
        Result  -1 = doctor not found (update case)
        Result  -2 = userName already used by another doctor or a user
        Result  -3 = centerId is not an existing center
        Result  -4 = titleId is not a value of the title pick list
        Result  -5 = gender is not a value of the gender pick list
        Result  -6 = specializationId does not exist
        Result  -7 = departmentId does not exist
        Result  -8 = sendReportCopyVia has an id that does not exist
        Result  -9 = activeInCenters has a center id that does not exist
        Result -10 = isCreateLogin = 1 without userName, or without a password (none saved yet)
        Result -11 = another doctor of the same center has this doctorName and contact
    */
    DECLARE @Result INT;
    DECLARE @Title VARCHAR(20), @Specialization VARCHAR(100), @Department VARCHAR(100);

    SELECT @Title = value FROM dbo.PickListMaster WHERE id = @TitleId AND name = 'title';
    SELECT @Specialization = specializationName FROM dbo.DoctorSpecializationMaster
    WHERE specializationId = @SpecializationId;
    SELECT @Department = departmentName FROM dbo.DoctorDepartmentMaster
    WHERE departmentId = @DepartmentId;

    -- no login = no user name / password
    IF @IsCreateLogin = 0
        SELECT @UserName = NULL, @PasswordHash = NULL;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the doctor keeps its own center (also the center of the duplicate check)
        IF @DoctorId <> 0
            SELECT @CenterId = centerId FROM dbo.DoctorMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE doctorId = @DoctorId;

        IF @DoctorId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.DoctorMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE doctorId = @DoctorId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF @Title IS NULL
            SET @Result = -4;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster WHERE name = 'gender' AND value = @Gender)
            SET @Result = -5;
        ELSE IF @Specialization IS NULL
            SET @Result = -6;
        ELSE IF @Department IS NULL
            SET @Result = -7;
        ELSE IF EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(@SendReportCopyVia, ''), ',') s
                        WHERE LTRIM(RTRIM(s.value)) <> ''
                          AND NOT EXISTS (SELECT 1 FROM dbo.SendReportCopyMaster r
                                          WHERE r.sendReportId = TRY_CAST(s.value AS INT)))
            SET @Result = -8;
        ELSE IF EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(@ActiveInCenters, ''), ',') s
                        WHERE LTRIM(RTRIM(s.value)) <> ''
                          AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster c
                                          WHERE c.centerId = TRY_CAST(s.value AS INT)))
            SET @Result = -9;
        ELSE IF @IsCreateLogin = 1
                AND (@UserName IS NULL
                     OR (@PasswordHash IS NULL
                         AND NOT EXISTS (SELECT 1 FROM dbo.DoctorMaster
                                         WHERE doctorId = @DoctorId AND passwordHash IS NOT NULL)))
            SET @Result = -10;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DoctorMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND doctorName = @DoctorName
                          AND contact = @Contact
                          AND doctorId <> @DoctorId)
            SET @Result = -11;
        ELSE IF @UserName IS NOT NULL
                AND (EXISTS (SELECT 1 FROM dbo.DoctorMaster WITH (UPDLOCK, HOLDLOCK)
                             WHERE userName = @UserName AND doctorId <> @DoctorId)
                     OR EXISTS (SELECT 1 FROM dbo.UserMaster WHERE userName = @UserName))
            SET @Result = -2;
        ELSE IF @DoctorId = 0
        BEGIN
            INSERT INTO dbo.DoctorMaster
                (centerId, titleId, title, doctorName, gender, dob, contact, email, address,
                 specializationId, specialization, departmentId, department,
                 canApproveLabReport, isActive, sendReportCopyVia, doctorPhoto, doctorSignature,
                 activeInCenters, isCreateLogin, userName, passwordHash, createdBy)
            VALUES
                (@CenterId, @TitleId, @Title, @DoctorName, @Gender, @Dob, @Contact, @Email, @Address,
                 @SpecializationId, @Specialization, @DepartmentId, @Department,
                 @CanApproveLabReport, @IsActive, @SendReportCopyVia, @DoctorPhoto, @DoctorSignature,
                 @ActiveInCenters, @IsCreateLogin, @UserName, @PasswordHash, @ModifiedBy);

            SET @DoctorId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            -- centerId stays the center the doctor was created in
            UPDATE dbo.DoctorMaster SET
                titleId             = @TitleId,
                title               = @Title,
                doctorName          = @DoctorName,
                gender              = @Gender,
                dob                 = @Dob,
                contact             = @Contact,
                email               = @Email,
                address             = @Address,
                specializationId    = @SpecializationId,
                specialization      = @Specialization,
                departmentId        = @DepartmentId,
                department          = @Department,
                canApproveLabReport = @CanApproveLabReport,
                isActive            = @IsActive,
                sendReportCopyVia   = @SendReportCopyVia,
                doctorPhoto         = @DoctorPhoto,
                doctorSignature     = @DoctorSignature,
                activeInCenters     = @ActiveInCenters,
                isCreateLogin       = @IsCreateLogin,
                userName            = @UserName,
                -- no login = no password; a login without a new password keeps the saved one
                passwordHash        = CASE WHEN @IsCreateLogin = 0 THEN NULL
                                           ELSE ISNULL(@PasswordHash, passwordHash) END,
                lastModifiedBy      = @ModifiedBy,
                lastModifiedOn      = SYSDATETIME()
            WHERE doctorId = @DoctorId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @DoctorId AS DoctorId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
