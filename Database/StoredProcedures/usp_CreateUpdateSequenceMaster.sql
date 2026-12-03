CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateSequenceMaster
    @SequenceId      INT          = 0,      -- 0 = create, > 0 = update that sequence
    @CenterId        INT,                   -- dbo.CenterMaster.centerId the sequence belongs to
    @Name            VARCHAR(50),
    @Prefix          VARCHAR(10)  = '',
    @FirstSeparator  VARCHAR(1)   = '',
    @FyFormatId      TINYINT      = 0,      -- 0 = none, 1 = FY end year (2027), 2 = FY session (26-27)
    @FyFormat        VARCHAR(10)  = '',     -- the selected value: '', '2027' or '26-27'
    @SecondSeparator VARCHAR(1)   = '',
    @Length          TINYINT,
    @Preview         VARCHAR(50)  = NULL,
    @IsActive        BIT          = 1,
    @ModifiedBy      VARCHAR(50)  = NULL,   -- logged-in userName (createdBy / modifiedBy)
    @IpAddress       VARCHAR(45)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, SequenceId
        Result  1 = created   (SequenceId = new id)
        Result  2 = updated
        Result -1 = sequence not found (update case)
        (-2, duplicate name, is no longer returned: name = sequence type, see migration 015)
        Result -3 = centerId is not an existing center
    */
    DECLARE @Result INT;
    IF @FyFormatId = 0 SET @FyFormat = '';   -- none = no value

    BEGIN TRY
        BEGIN TRAN;

        IF @SequenceId <> 0
           AND NOT EXISTS (SELECT 1 FROM dbo.SequenceMaster WITH (UPDLOCK, HOLDLOCK)
                           WHERE sequenceId = @SequenceId)
        BEGIN
            SET @Result = -1;
        END
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId)
        BEGIN
            SET @Result = -3;
        END
        ELSE IF @SequenceId = 0
        BEGIN
            INSERT INTO dbo.SequenceMaster
                (centerId, name, prefix, firstSeparator, fyFormatId, fyFormat,
                 secondSeparator, length, preview, isActive, createdBy, ipAddress)
            VALUES
                (@CenterId, @Name, @Prefix, @FirstSeparator, @FyFormatId, @FyFormat,
                 @SecondSeparator, @Length, @Preview, @IsActive, @ModifiedBy, @IpAddress);

            SET @SequenceId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.SequenceMaster SET
                centerId        = @CenterId,
                name            = @Name,
                prefix          = @Prefix,
                firstSeparator  = @FirstSeparator,
                fyFormatId      = @FyFormatId,
                fyFormat        = @FyFormat,
                secondSeparator = @SecondSeparator,
                length          = @Length,
                preview         = @Preview,
                isActive        = @IsActive,
                modifiedBy      = @ModifiedBy,
                modifiedOn      = SYSDATETIME(),
                ipAddress       = @IpAddress
            WHERE sequenceId = @SequenceId;

            SET @Result = 2;
        END

        COMMIT;

        SELECT @Result AS Result, @SequenceId AS SequenceId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
