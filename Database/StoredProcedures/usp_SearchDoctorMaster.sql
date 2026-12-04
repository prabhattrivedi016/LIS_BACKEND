CREATE OR ALTER PROCEDURE dbo.usp_SearchDoctorMaster
    @CenterId         INT          = NULL,  -- doctors created in this center or active in it (activeInCenters)
    @FromDate         DATE         = NULL,  -- createdOn on or after this date
    @ToDate           DATE         = NULL,  -- createdOn on or before this date (whole day included)
    @DoctorName       VARCHAR(100) = NULL,  -- partial match
    @Contact          VARCHAR(10)  = NULL,  -- partial match
    @Email            VARCHAR(150) = NULL,  -- partial match
    @Gender           VARCHAR(10)  = NULL,  -- exact
    @SpecializationId INT          = NULL,  -- exact
    @DepartmentId     INT          = NULL,  -- exact
    @IsActive         BIT          = NULL   -- exact
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. The API escapes LIKE wildcards (%, _, [).
    -- Same columns as dbo.usp_GetDoctorMaster (no password hash).
    SELECT d.doctorId, d.centerId, d.titleId, d.title, d.doctorName, d.gender, d.dob,
           d.contact, d.email, d.address,
           d.specializationId, d.specialization, d.departmentId, d.department,
           CAST(d.canApproveLabReport AS INT) AS canApproveLabReport,
           CAST(d.isActive AS INT) AS isActive,
           d.sendReportCopyVia, d.doctorPhoto, d.doctorSignature, d.activeInCenters,
           CAST(d.isCreateLogin AS INT) AS isCreateLogin, d.userName,
           d.createdBy, d.createdOn, d.lastModifiedBy, d.lastModifiedOn, d.uniqueId
    FROM dbo.DoctorMaster d
    WHERE (@CenterId IS NULL
           OR d.centerId = @CenterId
           OR EXISTS (SELECT 1 FROM STRING_SPLIT(ISNULL(d.activeInCenters, ''), ',') s
                      WHERE TRY_CAST(s.value AS INT) = @CenterId))
      AND (@FromDate         IS NULL OR d.createdOn >= @FromDate)
      AND (@ToDate           IS NULL OR d.createdOn <  DATEADD(DAY, 1, @ToDate))
      AND (@DoctorName       IS NULL OR d.doctorName LIKE '%' + @DoctorName + '%')
      AND (@Contact          IS NULL OR d.contact    LIKE '%' + @Contact + '%')
      AND (@Email            IS NULL OR d.email      LIKE '%' + @Email + '%')
      AND (@Gender           IS NULL OR d.gender = @Gender)
      AND (@SpecializationId IS NULL OR d.specializationId = @SpecializationId)
      AND (@DepartmentId     IS NULL OR d.departmentId = @DepartmentId)
      AND (@IsActive         IS NULL OR d.isActive = @IsActive)
    ORDER BY d.doctorName
    OPTION (RECOMPILE);
END
