CREATE OR ALTER PROCEDURE dbo.usp_GetLetterHeadMaster
    @LetterHeadId INT = NULL, @CenterId INT = NULL, @TypeId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT letterHeadId, centerId, typeId, paddingLeft, paddingRight, paddingTop, paddingBottom, image, createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.LetterHeadMaster
    WHERE (@LetterHeadId IS NULL OR letterHeadId = @LetterHeadId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@TypeId IS NULL OR typeId = @TypeId)
    ORDER BY centerId, typeId
    OPTION (RECOMPILE);
END
