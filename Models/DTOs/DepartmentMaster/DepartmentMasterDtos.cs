using LisBackend.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.DepartmentMaster;

/// <summary>Query-string filters for GET /api/Admin/getDepartmentMaster (both optional).</summary>
public class DepartmentMasterQueryDto
{
    [FromQuery(Name = "departmentId")]
    [Range(1, int.MaxValue, ErrorMessage = "departmentId must be a positive number.")]
    public int? DepartmentId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetDepartmentMaster.</summary>
public class DepartmentMasterDto
{
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? DepartmentCode { get; set; }
    public int? ReportFormatId { get; set; }
    public string? ReportFormat { get; set; }
    public int? HeadId { get; set; }
    /// <summary>Department head shown on reports.</summary>
    public string? Head { get; set; }
    public int PrintOnSeparatePage { get; set; }
    public int PrintPatientPhoto { get; set; }
    public string? ReportFooterNote { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateDepartmentMaster.
/// departmentId = 0 creates a department; departmentId &gt; 0 updates that department.
/// </summary>
public class CreateUpdateDepartmentMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "departmentId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "departmentId must be 0 (create) or a positive number (update).")]
    public int? DepartmentId { get; set; }

    /// <summary>Unique.</summary>
    [Required(ErrorMessage = "departmentName is required.")]
    [MaxLength(100, ErrorMessage = "departmentName can be at most 100 characters.")]
    public string? DepartmentName { get; set; }

    /// <summary>Unique; letters and numbers only.</summary>
    [Required(ErrorMessage = "departmentCode is required.")]
    [RegularExpression(@"^[A-Za-z0-9]{1,10}$", ErrorMessage = "departmentCode must be 1-10 letters or numbers.")]
    public string? DepartmentCode { get; set; }

    /// <summary>A 'reportFormat' option (getDepartmentOptionMaster?optionType=reportFormat); null = none.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "reportFormatId must be a positive number.")]
    public int? ReportFormatId { get; set; }

    /// <summary>A 'head' option (getDepartmentOptionMaster?optionType=head); null = none.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "headId must be a positive number.")]
    public int? HeadId { get; set; }

    [Range(0, 1, ErrorMessage = "printOnSeparatePage must be 1 or 0.")]
    public int? PrintOnSeparatePage { get; set; }

    [Range(0, 1, ErrorMessage = "printPatientPhoto must be 1 or 0.")]
    public int? PrintPatientPhoto { get; set; }

    [MaxLength(500, ErrorMessage = "reportFooterNote can be at most 500 characters.")]
    public string? ReportFooterNote { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DepartmentName is not null && string.IsNullOrWhiteSpace(DepartmentName))
            yield return new ValidationResult("departmentName is required.", [nameof(DepartmentName)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateDepartmentMaster (column "Result").</summary>
public enum DepartmentSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    DuplicateCode = -3,
    InvalidReportFormat = -4,
    InvalidHead = -5
}

/// <summary>Row returned by dbo.usp_CreateUpdateDepartmentMaster: Result, DepartmentId.</summary>
public class DepartmentSaveResultDto
{
    public DepartmentSaveStatus Result { get; set; }
    public int DepartmentId { get; set; }
}

/// <summary>Query-string filters for GET /api/Admin/getDepartmentOptionMaster (all optional).</summary>
public class DepartmentOptionQueryDto
{
    [FromQuery(Name = "optionId")]
    [Range(1, int.MaxValue, ErrorMessage = "optionId must be a positive number.")]
    public int? OptionId { get; set; }

    /// <summary>"reportFormat" or "head" (empty = both).</summary>
    [FromQuery(Name = "optionType")]
    [RegularExpression("^(reportFormat|head)$", ErrorMessage = "optionType must be \"reportFormat\" or \"head\".")]
    public string? OptionType { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetDepartmentOptionMaster.</summary>
public class DepartmentOptionDto
{
    public int OptionId { get; set; }
    public string? OptionType { get; set; }
    public string? OptionName { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateDepartmentOption.
/// optionId = 0 creates; &gt; 0 renames that option (its type is kept; departments get the new name).
/// </summary>
public class CreateUpdateDepartmentOptionDto : IValidatableObject
{
    [Required(ErrorMessage = "optionId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "optionId must be 0 (create) or a positive number (update).")]
    public int? OptionId { get; set; }

    [Required(ErrorMessage = "optionType is required.")]
    [RegularExpression("^(reportFormat|head)$", ErrorMessage = "optionType must be \"reportFormat\" or \"head\".")]
    public string? OptionType { get; set; }

    /// <summary>Unique per type.</summary>
    [Required(ErrorMessage = "optionName is required.")]
    [MaxLength(100, ErrorMessage = "optionName can be at most 100 characters.")]
    public string? OptionName { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (OptionName is not null && string.IsNullOrWhiteSpace(OptionName))
            yield return new ValidationResult("optionName is required.", [nameof(OptionName)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateDepartmentOptionMaster (column "Result").</summary>
public enum DepartmentOptionSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidType = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateDepartmentOptionMaster: Result, OptionId.</summary>
public class DepartmentOptionSaveResultDto
{
    public DepartmentOptionSaveStatus Result { get; set; }
    public int OptionId { get; set; }
}

/// <summary>
/// JSON body for QUERY /api/Admin/searchDepartmentMaster. Every filter is optional.
/// departmentName, departmentCode = contains; reportFormatId, headId, isActive = exact;
/// fromDate / toDate (yyyy-MM-dd) filter on createdOn, both days included.
/// </summary>
public class SearchDepartmentMasterQueryDto : CreatedOnSearchDto
{
    [MaxLength(100, ErrorMessage = "departmentName can be at most 100 characters.")]
    public string? DepartmentName { get; set; }

    [MaxLength(10, ErrorMessage = "departmentCode can be at most 10 characters.")]
    public string? DepartmentCode { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "reportFormatId must be a positive number.")]
    public int? ReportFormatId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "headId must be a positive number.")]
    public int? HeadId { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
