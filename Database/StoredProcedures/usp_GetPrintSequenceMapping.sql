CREATE OR ALTER PROCEDURE dbo.usp_GetPrintSequenceMapping
    @MappingId INT = NULL, @CenterId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Print Settings > Sequence Mapping, with the sequence's preview
    SELECT m.mappingId, m.centerId, m.roleId, m.sequenceType, m.sequenceId, s.preview,
           m.createdBy, m.createdOn, m.lastModifiedBy, m.lastModifiedOn, m.ipAddress, m.uniqueId
    FROM dbo.PrintSequenceMapping m
    LEFT JOIN dbo.SequenceMaster s ON s.sequenceId = m.sequenceId
    WHERE (@MappingId IS NULL OR m.mappingId = @MappingId)
      AND (@CenterId IS NULL OR m.centerId = @CenterId)
    ORDER BY m.centerId, m.roleId, m.sequenceType
    OPTION (RECOMPILE);
END
