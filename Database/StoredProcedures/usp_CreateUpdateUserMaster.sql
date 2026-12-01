CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateUserMaster
    @UserId              INT           = 0,      -- 0 = create, > 0 = update that user
    @Name                NVARCHAR(100),
    @Gender              VARCHAR(10),            -- PickListMaster value where name = 'gender' (Male / Female / Other)
    @Dob                 DATE          = NULL,
    @Contact             VARCHAR(10)   = NULL,
    @Email               NVARCHAR(150) = NULL,
    @Address             NVARCHAR(250) = NULL,
    @IsActive            BIT           = 1,
    @UserName            VARCHAR(50),            -- typed on the login page, unique
    @LoginType           INT,                    -- PickListMaster id where name = 'loginType'
    @IsMultiLogin        BIT           = NULL,   -- NULL: create = 0, update = keep current
    @ActiveInCenters     VARCHAR(200)  = NULL,   -- centers the user can log in to, e.g. '1,2,3'
    @PasswordHash        VARCHAR(255)  = NULL,   -- NULL on update = keep the current password
    @ProfilePasswordHash VARCHAR(255)  = NULL,   -- NULL on update = keep the current one
    @ModifiedBy          VARCHAR(50)   = NULL,   -- logged-in userName (CreatedBy / LastModifiedBy)
    @IpAddress           VARCHAR(45)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, UserId
        Result  1 = created   (UserId = new id)
        Result  2 = updated
        Result -1 = user not found (update case)
        Result -2 = userName already used by another user
        Result -3 = loginType is not a valid loginType pick list id
        Result -4 = password missing when creating a user
        Result -5 = activeInCenters has a center id that does not exist
        Result -6 = gender is not a value of the gender pick list (PickListMaster name = 'gender')
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @UserId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.UserMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE UserId = @UserId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF EXISTS (SELECT 1 FROM dbo.UserMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE UserName = @UserName AND UserId <> @UserId)
        BEGIN
            SET @Result = -2;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster
                            WHERE id = @LoginType AND name = 'loginType')
        BEGIN
            SET @Result = -3;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.PickListMaster
                            WHERE name = 'gender' AND value = @Gender)
        BEGIN
            SET @Result = -6;
        END
        ELSE IF EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(@ActiveInCenters, ''), ',') s
                        WHERE LTRIM(RTRIM(s.value)) <> ''
                          AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster c
                                          WHERE c.centerId = TRY_CAST(s.value AS INT)))
        BEGIN
            SET @Result = -5;
        END
        ELSE IF @UserId = 0 AND @PasswordHash IS NULL
        BEGIN
            SET @Result = -4;
        END
        ELSE IF @UserId = 0
        BEGIN
            INSERT INTO dbo.UserMaster
                (Name, Gender, Dob, Contact, Email, Address, IsActive,
                 UserName, PasswordHash, ProfilePasswordHash, LoginType, IsMultiLogin, ActiveInCenters,
                 CreatedBy, IpAddress)
            VALUES
                (@Name, @Gender, @Dob, @Contact, @Email, @Address, @IsActive,
                 @UserName, @PasswordHash, @ProfilePasswordHash, @LoginType, COALESCE(@IsMultiLogin, 0), @ActiveInCenters,
                 @ModifiedBy, @IpAddress);

            SET @UserId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.UserMaster SET
                Name                = @Name,
                Gender              = @Gender,
                Dob                 = @Dob,
                Contact             = @Contact,
                Email               = @Email,
                Address             = @Address,
                IsActive            = @IsActive,
                UserName            = @UserName,
                LoginType           = @LoginType,
                IsMultiLogin        = COALESCE(@IsMultiLogin, IsMultiLogin),
                ActiveInCenters     = @ActiveInCenters,
                PasswordHash        = COALESCE(@PasswordHash, PasswordHash),
                ProfilePasswordHash = COALESCE(@ProfilePasswordHash, ProfilePasswordHash),
                LastModifiedBy      = @ModifiedBy,
                LastModifiedOn      = SYSDATETIME(),
                IpAddress           = @IpAddress
            WHERE UserId = @UserId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @UserId AS UserId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
