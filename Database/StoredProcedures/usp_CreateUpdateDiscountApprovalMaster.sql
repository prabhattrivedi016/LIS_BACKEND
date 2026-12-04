CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateDiscountApprovalMaster
    @DiscountApprovalId   INT          = 0,     -- 0 = create, > 0 = update that discount approval
    @DiscountApprovalName VARCHAR(100),
    @CenterIds            VARCHAR(MAX),         -- mapped centers, comma-separated ids (at least one)
    @IsActive             BIT          = 1,
    @ModifiedBy           VARCHAR(50)  = NULL   -- logged-in userName (createdBy / lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, DiscountApprovalId
        Result  1 = created   (DiscountApprovalId = new id)
        Result  2 = updated
        Result -1 = discount approval not found (update case)
        Result -2 = discountApprovalName already used by another discount approval
        Result -3 = centerIds is empty or has an id that is not an existing center
    */
    DECLARE @Result INT;

    -- the mapped centers; a value that is not a number stays NULL (-> -3)
    DECLARE @Centers TABLE (centerId INT NULL);
    INSERT INTO @Centers (centerId)
    SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(ISNULL(@CenterIds, ''), ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    BEGIN TRY
        BEGIN TRAN;

        IF @DiscountApprovalId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.DiscountApprovalMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE discountApprovalId = @DiscountApprovalId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM @Centers)
             OR EXISTS (SELECT 1 FROM @Centers t
                        WHERE t.centerId IS NULL
                           OR NOT EXISTS (SELECT 1 FROM dbo.CenterMaster c WHERE c.centerId = t.centerId))
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.DiscountApprovalMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE discountApprovalName = @DiscountApprovalName
                          AND discountApprovalId <> @DiscountApprovalId)
            SET @Result = -2;
        ELSE
        BEGIN
            IF @DiscountApprovalId = 0
            BEGIN
                INSERT INTO dbo.DiscountApprovalMaster (discountApprovalName, isActive, createdBy)
                VALUES (@DiscountApprovalName, @IsActive, @ModifiedBy);

                SET @DiscountApprovalId = CAST(SCOPE_IDENTITY() AS INT);
                SET @Result = 1;
            END
            ELSE
            BEGIN
                UPDATE dbo.DiscountApprovalMaster SET
                    discountApprovalName = @DiscountApprovalName,
                    isActive             = @IsActive,
                    lastModifiedBy       = @ModifiedBy,
                    lastModifiedOn       = SYSDATETIME()
                WHERE discountApprovalId = @DiscountApprovalId;

                SET @Result = 2;
            END

            -- the center mapping becomes exactly @CenterIds: drop the unmapped, add the new
            DELETE FROM dbo.DiscountApprovalCenterMapping
            WHERE discountApprovalId = @DiscountApprovalId
              AND centerId NOT IN (SELECT centerId FROM @Centers);

            INSERT INTO dbo.DiscountApprovalCenterMapping (discountApprovalId, centerId, createdBy)
            SELECT @DiscountApprovalId, t.centerId, @ModifiedBy
            FROM @Centers t
            WHERE NOT EXISTS (SELECT 1 FROM dbo.DiscountApprovalCenterMapping m
                              WHERE m.discountApprovalId = @DiscountApprovalId
                                AND m.centerId = t.centerId);
        END

        COMMIT;

        SELECT @Result AS Result, @DiscountApprovalId AS DiscountApprovalId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
