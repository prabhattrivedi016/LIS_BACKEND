CREATE OR ALTER PROCEDURE dbo.usp_GetDoctorDepartmentMaster
    @DepartmentId INT = NULL,  -- one department
    @IsActive BIT = NULL  -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT departmentId, departmentName, isActive, createdBy, createdOn,
           lastModifiedBy, lastModifiedOn, uniqueId
    FROM dbo.DoctorDepartmentMaster
    WHERE (@DepartmentId IS NULL OR departmentId = @DepartmentId)
      AND (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY departmentName
    OPTION (RECOMPILE);
END
