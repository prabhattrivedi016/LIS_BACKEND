CREATE OR ALTER PROCEDURE dbo.usp_GetReferDoctorMaster
    @ReferDoctorId INT = NULL,  -- one refer doctor
    @CenterId      INT = NULL,  -- that center's refer doctors
    @IsActive      BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT referDoctorId, centerId, titleId, title, doctorName, contact, clinicName, address,
           proId, proName, CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.ReferDoctorMaster
    WHERE (@ReferDoctorId IS NULL OR referDoctorId = @ReferDoctorId)
      AND (@CenterId IS NULL OR centerId = @CenterId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY doctorName
    OPTION (RECOMPILE);
END
