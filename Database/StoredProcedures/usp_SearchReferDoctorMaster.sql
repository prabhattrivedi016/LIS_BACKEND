CREATE OR ALTER PROCEDURE dbo.usp_SearchReferDoctorMaster
    @CenterId   INT          = NULL,  -- that center's refer doctors
    @FromDate   DATE         = NULL,  -- createdOn on or after this date
    @ToDate     DATE         = NULL,  -- createdOn on or before this date (whole day included)
    @DoctorName VARCHAR(100) = NULL,  -- partial match
    @Contact    VARCHAR(10)  = NULL,  -- partial match
    @ClinicName VARCHAR(150) = NULL,  -- partial match
    @ProId      INT          = NULL,  -- exact
    @IsActive   BIT          = NULL   -- exact
AS
BEGIN
    SET NOCOUNT ON;

    -- Every filter is optional: NULL = not applied. The API escapes LIKE wildcards (%, _, [).
    -- Same columns as dbo.usp_GetReferDoctorMaster.
    SELECT referDoctorId, centerId, titleId, title, doctorName, contact, clinicName, address,
           proId, proName, CAST(isActive AS INT) AS isActive,
           createdBy, createdOn, lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.ReferDoctorMaster
    WHERE (@CenterId   IS NULL OR centerId = @CenterId)
      AND (@FromDate   IS NULL OR createdOn >= @FromDate)
      AND (@ToDate     IS NULL OR createdOn <  DATEADD(DAY, 1, @ToDate))
      AND (@DoctorName IS NULL OR doctorName LIKE '%' + @DoctorName + '%')
      AND (@Contact    IS NULL OR contact    LIKE '%' + @Contact + '%')
      AND (@ClinicName IS NULL OR clinicName LIKE '%' + @ClinicName + '%')
      AND (@ProId      IS NULL OR proId = @ProId)
      AND (@IsActive   IS NULL OR isActive = @IsActive)
    ORDER BY doctorName
    OPTION (RECOMPILE);
END
