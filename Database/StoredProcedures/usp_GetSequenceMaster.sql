CREATE OR ALTER PROCEDURE dbo.usp_GetSequenceMaster
    @SequenceId INT = NULL,
    @CenterId   INT = NULL,
    @IsActive   BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- ipAddress is never returned.
    SELECT
        sequenceId, centerId, name, prefix, firstSeparator,
        fyFormatId, fyFormat, secondSeparator, length, preview, isActive,
        createdBy, createdOn, modifiedBy, modifiedOn, uniqueId
    FROM dbo.SequenceMaster
    WHERE (@SequenceId IS NULL OR sequenceId = @SequenceId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY name
    OPTION (RECOMPILE);
END
