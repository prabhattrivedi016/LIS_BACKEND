CREATE OR ALTER PROCEDURE dbo.usp_GetDoctorSpecializationMaster
    @SpecializationId INT = NULL,  -- one specialization
    @IsActive BIT = NULL  -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT specializationId, specializationName, isActive, createdBy, createdOn,
           lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.DoctorSpecializationMaster
    WHERE (@SpecializationId IS NULL OR specializationId = @SpecializationId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY specializationName
    OPTION (RECOMPILE);
END
