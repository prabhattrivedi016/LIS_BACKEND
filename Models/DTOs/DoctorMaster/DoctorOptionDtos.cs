using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.DoctorMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getDoctorSpecializationMaster.
/// Every filter is optional; leave them out to get every specialization.
/// </summary>
public class DoctorSpecializationQueryDto
{
    [FromQuery(Name = "specializationId")]
    [Range(1, int.MaxValue, ErrorMessage = "specializationId must be a positive number.")]
    public int? SpecializationId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetDoctorSpecializationMaster.</summary>
public class DoctorSpecializationDto
{
    public int SpecializationId { get; set; }
    public string? SpecializationName { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateDoctorSpecialization.
/// specializationId = 0 creates; &gt; 0 updates that specialization.
/// </summary>
public class CreateUpdateDoctorSpecializationDto : IValidatableObject
{
    [Required(ErrorMessage = "specializationId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "specializationId must be 0 (create) or a positive number (update).")]
    public int? SpecializationId { get; set; }

    [Required(ErrorMessage = "specializationName is required.")]
    [MaxLength(100, ErrorMessage = "specializationName can be at most 100 characters.")]
    public string? SpecializationName { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SpecializationName is not null && string.IsNullOrWhiteSpace(SpecializationName))
            yield return new ValidationResult("specializationName is required.", ["specializationName"]);
    }
}

/// <summary>
/// Query-string filters for GET /api/Admin/getDoctorDepartmentMaster.
/// Every filter is optional; leave them out to get every department.
/// </summary>
public class DoctorDepartmentQueryDto
{
    [FromQuery(Name = "departmentId")]
    [Range(1, int.MaxValue, ErrorMessage = "departmentId must be a positive number.")]
    public int? DepartmentId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetDoctorDepartmentMaster.</summary>
public class DoctorDepartmentDto
{
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateDoctorDepartment.
/// departmentId = 0 creates; &gt; 0 updates that department.
/// </summary>
public class CreateUpdateDoctorDepartmentDto : IValidatableObject
{
    [Required(ErrorMessage = "departmentId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "departmentId must be 0 (create) or a positive number (update).")]
    public int? DepartmentId { get; set; }

    [Required(ErrorMessage = "departmentName is required.")]
    [MaxLength(100, ErrorMessage = "departmentName can be at most 100 characters.")]
    public string? DepartmentName { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DepartmentName is not null && string.IsNullOrWhiteSpace(DepartmentName))
            yield return new ValidationResult("departmentName is required.", ["departmentName"]);
    }
}

/// <summary>Outcome codes of usp_CreateUpdateDoctorSpecializationMaster / usp_CreateUpdateDoctorDepartmentMaster.</summary>
public enum DoctorOptionSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2
}

/// <summary>Row returned by usp_CreateUpdateDoctorSpecializationMaster: Result, SpecializationId.</summary>
public class DoctorSpecializationSaveResultDto
{
    public DoctorOptionSaveStatus Result { get; set; }
    public int SpecializationId { get; set; }
}

/// <summary>Row returned by usp_CreateUpdateDoctorDepartmentMaster: Result, DepartmentId.</summary>
public class DoctorDepartmentSaveResultDto
{
    public DoctorOptionSaveStatus Result { get; set; }
    public int DepartmentId { get; set; }
}

/// <summary>
/// Query-string filters for GET /api/Admin/getSendReportCopyMaster ("Send Report Copy Via" options).
/// Every filter is optional; leave them out to get every option.
/// </summary>
public class SendReportCopyQueryDto
{
    [FromQuery(Name = "sendReportId")]
    [Range(1, int.MaxValue, ErrorMessage = "sendReportId must be a positive number.")]
    public int? SendReportId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetSendReportCopyMaster.</summary>
public class SendReportCopyDto
{
    public int SendReportId { get; set; }
    public string? ReportName { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateSendReportCopy.
/// sendReportId = 0 creates; &gt; 0 updates that option.
/// </summary>
public class CreateUpdateSendReportCopyDto : IValidatableObject
{
    [Required(ErrorMessage = "sendReportId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "sendReportId must be 0 (create) or a positive number (update).")]
    public int? SendReportId { get; set; }

    [Required(ErrorMessage = "reportName is required.")]
    [MaxLength(100, ErrorMessage = "reportName can be at most 100 characters.")]
    public string? ReportName { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReportName is not null && string.IsNullOrWhiteSpace(ReportName))
            yield return new ValidationResult("reportName is required.", ["reportName"]);
    }
}

/// <summary>Row returned by usp_CreateUpdateSendReportCopyMaster: Result, SendReportId.</summary>
public class SendReportCopySaveResultDto
{
    public DoctorOptionSaveStatus Result { get; set; }
    public int SendReportId { get; set; }
}
