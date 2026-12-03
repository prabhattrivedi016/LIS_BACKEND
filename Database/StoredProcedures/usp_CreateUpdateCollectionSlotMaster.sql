CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateCollectionSlotMaster
    @SlotId     INT         = 0,     -- 0 = create, > 0 = update that slot
    @CenterId   INT,                 -- the center the slot belongs to (kept on update)
    @StartTime  TIME(0),
    @EndTime    TIME(0),
    @IsActive   BIT         = 1,
    @ModifiedBy VARCHAR(50) = NULL   -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SlotId
        Result  1 = created   (SlotId = new id)
        Result  2 = updated
        Result -1 = slot not found (update case)
        Result -2 = another slot of the center has the same start and end time
        Result -3 = start and end time are the same
        Result -4 = centerId is not an existing center
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        -- on update the slot keeps its own center
        IF @SlotId <> 0
            SELECT @CenterId = centerId FROM dbo.CollectionSlotMaster WITH (UPDLOCK, HOLDLOCK)
            WHERE slotId = @SlotId;

        IF @SlotId <> 0 AND @@ROWCOUNT = 0
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
            SET @Result = -4;
        ELSE IF @StartTime = @EndTime
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.CollectionSlotMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND startTime = @StartTime AND endTime = @EndTime
                          AND slotId <> @SlotId)
            SET @Result = -2;
        ELSE IF @SlotId = 0
        BEGIN
            INSERT INTO dbo.CollectionSlotMaster (centerId, startTime, endTime, isActive, createdBy)
            VALUES (@CenterId, @StartTime, @EndTime, @IsActive, @ModifiedBy);

            SET @SlotId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.CollectionSlotMaster SET
                startTime  = @StartTime,
                endTime    = @EndTime,
                isActive   = @IsActive,
                modifiedBy = @ModifiedBy,
                modifiedOn = SYSDATETIME()
            WHERE slotId = @SlotId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @SlotId AS SlotId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
