CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateProMaster
    @ProId      INT          = 0,     -- 0 = create, > 0 = update that PRO
    @CenterId   INT,                  -- the center the PRO belongs to (kept on update)
    @ProName    VARCHAR(100),
    @Contact    VARCHAR(10),
    @IsActive   BIT          = 1,
    @ModifiedBy VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, ProId
        Result  1 = created   (ProId = new id)
        Result  2 = updated
        Result -1 = PRO not found (update case)
        Result -2 = proName already used by another PRO of the same center
        Result -3 = centerId is not an existing center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the PRO keeps its own center
        IF @ProId <> 0
            SELECT @CenterId = centerId FROM dbo.ProMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE proId = @ProId;

        IF @ProId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.ProMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND proName = @ProName AND proId <> @ProId)
            SET @Result = -2;
        ELSE IF @ProId = 0
        BEGIN
            INSERT INTO dbo.ProMaster (centerId, proName, contact, isActive, createdBy)
            VALUES (@CenterId, @ProName, @Contact, @IsActive, @ModifiedBy);

            SET @ProId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.ProMaster SET
                proName        = @ProName,
                contact        = @Contact,
                isActive       = @IsActive,
                lastModifiedBy = @ModifiedBy,
                lastModifiedOn = SYSDATETIME()
            WHERE proId = @ProId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @ProId AS ProId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
