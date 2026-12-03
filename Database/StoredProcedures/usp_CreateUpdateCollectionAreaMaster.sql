CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateCollectionAreaMaster
    @AreaId             INT            = 0,     -- 0 = create, > 0 = update that area
    @CenterId           INT,                    -- dbo.CenterMaster.centerId the area belongs to
    @Pincode            CHAR(6),
    @AreaName           VARCHAR(100),
    @SlotId             INT            = NULL,  -- one of the center's slots (NULL = none)
    @MaxBookingsPerSlot INT            = NULL,
    @HomeVisitCharge    DECIMAL(10, 2) = NULL,  -- rupees
    @IsActive           BIT            = 1,
    @ModifiedBy         VARCHAR(50)    = NULL   -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, AreaId
        Result  1 = created   (AreaId = new id)
        Result  2 = updated
        Result -1 = area not found (update case)
        Result -2 = the center already has this pincode + area name
        Result -3 = centerId is not an existing center
        Result -4 = slotId is not a slot of that center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @AreaId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.CollectionAreaMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE areaId = @AreaId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -3;
        ELSE IF @SlotId IS NOT NULL
                AND NOT EXISTS (SELECT 1 FROM dbo.CollectionSlotMaster
                                WHERE slotId = @SlotId AND centerId = @CenterId)
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM dbo.CollectionAreaMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND pincode = @Pincode AND areaName = @AreaName
                          AND areaId <> @AreaId)
            SET @Result = -2;
        ELSE IF @AreaId = 0
        BEGIN
            INSERT INTO dbo.CollectionAreaMaster
                (centerId, pincode, areaName, slotId, maxBookingsPerSlot, homeVisitCharge, isActive, createdBy)
            VALUES
                (@CenterId, @Pincode, @AreaName, @SlotId, @MaxBookingsPerSlot, @HomeVisitCharge, @IsActive, @ModifiedBy);

            SET @AreaId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.CollectionAreaMaster SET
                centerId           = @CenterId,
                pincode            = @Pincode,
                areaName           = @AreaName,
                slotId             = @SlotId,
                maxBookingsPerSlot = @MaxBookingsPerSlot,
                homeVisitCharge    = @HomeVisitCharge,
                isActive           = @IsActive,
                modifiedBy         = @ModifiedBy,
                modifiedOn         = SYSDATETIME()
            WHERE areaId = @AreaId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @AreaId AS AreaId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
