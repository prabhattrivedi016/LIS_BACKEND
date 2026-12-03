CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateFieldBoyShiftMaster
    @ShiftId    INT         = 0,     -- 0 = create, > 0 = update that shift
    @StartTime  TIME(0),
    @EndTime    TIME(0),
    @IsActive   BIT         = 1,
    @ModifiedBy VARCHAR(50) = NULL   -- logged-in userName (createdBy / modifiedBy)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, ShiftId
        Result  1 = created   (ShiftId = new id)
        Result  2 = updated
        Result -1 = shift not found (update case)
        Result -2 = another shift has the same start and end time
        Result -3 = start and end time are the same
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @ShiftId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.FieldBoyShiftMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE shiftId = @ShiftId)
            SET @Result = -1;
        ELSE IF @StartTime = @EndTime
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.FieldBoyShiftMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE startTime = @StartTime AND endTime = @EndTime AND shiftId <> @ShiftId)
            SET @Result = -2;
        ELSE IF @ShiftId = 0
        BEGIN
            INSERT INTO dbo.FieldBoyShiftMaster (startTime, endTime, isActive, createdBy)
            VALUES (@StartTime, @EndTime, @IsActive, @ModifiedBy);

            SET @ShiftId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.FieldBoyShiftMaster SET
                startTime  = @StartTime,
                endTime    = @EndTime,
                isActive   = @IsActive,
                modifiedBy = @ModifiedBy,
                modifiedOn = SYSDATETIME()
            WHERE shiftId = @ShiftId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @ShiftId AS ShiftId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
