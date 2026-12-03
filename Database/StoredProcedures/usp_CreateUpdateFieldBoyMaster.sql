CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateFieldBoyMaster
    @FieldBoyId        INT          = 0,     -- 0 = create, > 0 = update that field boy
    @CenterId          INT,                  -- dbo.CenterMaster.centerId the field boy belongs to
    @FieldBoyCode      VARCHAR(20),
    @FullName          VARCHAR(100),
    @Mobile            VARCHAR(10),
    @Email             VARCHAR(100) = '',
    @IsMobileVerified  BIT          = 0,
    @IsEmailVerified   BIT          = 0,
    @ServicePincodes   VARCHAR(500) = NULL,  -- "400601,400602"
    @VehicleNumber     VARCHAR(15)  = '',
    @IsVehicleVerified BIT          = 0,
    @IdProof           VARCHAR(50)  = NULL,
    @MaxVisitsPerDay   INT          = NULL,
    @ShiftId           INT          = NULL,  -- dbo.FieldBoyShiftMaster (NULL = none)
    @IsActive          BIT          = 1,
    @ModifiedBy        VARCHAR(50)  = NULL,  -- logged-in userName (createdBy / modifiedBy)
    @IpAddress         VARCHAR(45)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, FieldBoyId
        Result  1 = created   (FieldBoyId = new id)
        Result  2 = updated
        Result -1 = field boy not found (update case)
        Result -2 = fieldBoyCode already used by another field boy of the same center
        Result -3 = centerId is not an existing center
        Result -4 = shiftId is not an existing shift
    */
    DECLARE @Result INT;
    SET @Email         = ISNULL(@Email, '');
    SET @VehicleNumber = ISNULL(@VehicleNumber, '');
    -- an empty value can't be verified
    IF @Mobile = ''        SET @IsMobileVerified  = 0;
    IF @Email = ''         SET @IsEmailVerified   = 0;
    IF @VehicleNumber = '' SET @IsVehicleVerified = 0;

    BEGIN TRY
        BEGIN TRAN;

        IF @FieldBoyId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.FieldBoyMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE fieldBoyId = @FieldBoyId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF @ShiftId IS NOT NULL
                AND NOT EXISTS (SELECT 1 FROM dbo.FieldBoyShiftMaster WHERE shiftId = @ShiftId)
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM dbo.FieldBoyMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId
                          AND fieldBoyCode = @FieldBoyCode
                          AND fieldBoyId <> @FieldBoyId)
            SET @Result = -2;
        ELSE IF @FieldBoyId = 0
        BEGIN
            INSERT INTO dbo.FieldBoyMaster
                (centerId, fieldBoyCode, fullName, mobile, email, isMobileVerified, isEmailVerified,
                 servicePincodes, vehicleNumber, isVehicleVerified, idProof, maxVisitsPerDay,
                 shiftId, isActive, createdBy, ipAddress)
            VALUES
                (@CenterId, @FieldBoyCode, @FullName, @Mobile, @Email, @IsMobileVerified, @IsEmailVerified,
                 @ServicePincodes, @VehicleNumber, @IsVehicleVerified, @IdProof, @MaxVisitsPerDay,
                 @ShiftId, @IsActive, @ModifiedBy, @IpAddress);

            SET @FieldBoyId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.FieldBoyMaster SET
                centerId          = @CenterId,
                fieldBoyCode      = @FieldBoyCode,
                fullName          = @FullName,
                mobile            = @Mobile,
                email             = @Email,
                isMobileVerified  = @IsMobileVerified,
                isEmailVerified   = @IsEmailVerified,
                servicePincodes   = @ServicePincodes,
                vehicleNumber     = @VehicleNumber,
                isVehicleVerified = @IsVehicleVerified,
                idProof           = @IdProof,
                maxVisitsPerDay   = @MaxVisitsPerDay,
                shiftId           = @ShiftId,
                isActive          = @IsActive,
                modifiedBy        = @ModifiedBy,
                modifiedOn        = SYSDATETIME(),
                ipAddress         = @IpAddress
            WHERE fieldBoyId = @FieldBoyId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @FieldBoyId AS FieldBoyId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
