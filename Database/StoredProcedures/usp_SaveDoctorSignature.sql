CREATE OR ALTER PROCEDURE dbo.usp_SaveDoctorSignature
    @SignatureId INT = 0, @CenterId INT, @DoctorId INT, @XSign INT, @YSign INT,
    @Signature NVARCHAR(MAX), @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    /*
      Returns Result, Id:  1 created, 2 updated, -1 not found, -2 the doctor already has a signature in the center,
      -3 unknown center, -4 unknown doctor
    */
    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;
        IF @SignatureId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.DoctorSignatureMaster WITH (UPDLOCK, HOLDLOCK) WHERE signatureId = @SignatureId)
            SET @Result = -1;
        ELSE IF (@CenterId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId))
            SET @Result = -3;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.DoctorMaster WHERE doctorId = @DoctorId)
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DoctorSignatureMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND doctorId = @DoctorId AND signatureId <> @SignatureId)
            SET @Result = -2;
        ELSE IF @SignatureId = 0
        BEGIN
            INSERT INTO dbo.DoctorSignatureMaster (centerId, doctorId, xSign, ySign, signature, createdBy)
            VALUES (@CenterId, @DoctorId, @XSign, @YSign, @Signature, @ModifiedBy);
            SET @SignatureId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.DoctorSignatureMaster SET centerId = @CenterId, doctorId = @DoctorId, xSign = @XSign,
                ySign = @YSign, signature = @Signature, lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
            WHERE signatureId = @SignatureId;
            SET @Result = 2;
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, @SignatureId AS Id;
END
