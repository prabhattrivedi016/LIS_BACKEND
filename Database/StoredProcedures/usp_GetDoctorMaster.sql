CREATE OR ALTER PROCEDURE dbo.usp_GetDoctorMaster
    @DoctorId INT = NULL,  -- one doctor
    @CenterId INT = NULL,  -- doctors created in that center or active in it (activeInCenters)
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- passwordHash is never returned
    SELECT d.doctorId, d.centerId, d.titleId, d.title, d.doctorName, d.gender, d.dob,
           d.contact, d.email, d.address,
           d.specializationId, d.specialization, d.departmentId, d.department,
           CAST(d.canApproveLabReport AS INT) AS canApproveLabReport,
           CAST(d.isActive AS INT) AS isActive,
           d.sendReportCopyVia, d.doctorPhoto, d.doctorSignature, d.activeInCenters,
           CAST(d.isCreateLogin AS INT) AS isCreateLogin, d.userName,
           d.createdBy, d.createdOn, d.lastModifiedBy, d.lastModifiedOn, d.uniqueId
    FROM dbo.DoctorMaster d
    WHERE (@DoctorId IS NULL OR d.doctorId = @DoctorId)
      AND (@IsActive IS NULL OR d.isActive = @IsActive)
      AND (@CenterId IS NULL
           OR d.centerId = @CenterId
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(d.activeInCenters, ''), ',') s
                      WHERE TRY_CAST(s.value AS INT) = @CenterId))
    ORDER BY d.doctorName
    OPTION (RECOMPILE);
END
