CREATE OR ALTER PROCEDURE dbo.usp_GetDoctorSignatureMaster
    @SignatureId INT = NULL, @CenterId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT signatureId, centerId, doctorId, xSign, ySign, signature, createdBy, createdOn, lastModifiedBy, lastModifiedOn, ipAddress, uniqueId
    FROM dbo.DoctorSignatureMaster
    WHERE (@SignatureId IS NULL OR signatureId = @SignatureId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
    ORDER BY centerId, signatureId
    OPTION (RECOMPILE);
END
