using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.FieldBoyMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getFieldBoyMaster. Every filter is optional.
/// centerId = that center's field boys.
/// </summary>
public class FieldBoyMasterQueryDto
{
    [FromQuery(Name = "fieldBoyId")]
    [Range(1, int.MaxValue, ErrorMessage = "fieldBoyId must be a positive number.")]
    public int? FieldBoyId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetFieldBoyMaster (ipAddress is never returned).</summary>
public class FieldBoyMasterDto
{
    public int FieldBoyId { get; set; }
    public int CenterId { get; set; }
    public string? FieldBoyCode { get; set; }
    public string? FullName { get; set; }
    public string? Mobile { get; set; }
    /// <summary>"" = none.</summary>
    public string? Email { get; set; }
    public int IsMobileVerified { get; set; }
    public int IsEmailVerified { get; set; }
    /// <summary>6 digit pincodes, comma separated, e.g. "400601,400602".</summary>
    public string? ServicePincodes { get; set; }
    /// <summary>"" = none.</summary>
    public string? VehicleNumber { get; set; }
    public int IsVehicleVerified { get; set; }
    public string? IdProof { get; set; }
    public int? MaxVisitsPerDay { get; set; }
    public int? ShiftId { get; set; }
    /// <summary>"HH:mm" of the shift (null = no shift).</summary>
    public string? ShiftStart { get; set; }
    public string? ShiftEnd { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateFieldBoyMaster.
/// fieldBoyId = 0 creates a field boy; fieldBoyId &gt; 0 updates that field boy.
/// </summary>
public class CreateUpdateFieldBoyMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "fieldBoyId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "fieldBoyId must be 0 (create) or a positive number (update).")]
    public int? FieldBoyId { get; set; }

    /// <summary>The center the field boy belongs to.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>Unique within the center.</summary>
    [Required(ErrorMessage = "fieldBoyCode is required.")]
    [MaxLength(20, ErrorMessage = "fieldBoyCode can be at most 20 characters.")]
    public string? FieldBoyCode { get; set; }

    [Required(ErrorMessage = "fullName is required.")]
    [MaxLength(100, ErrorMessage = "fullName can be at most 100 characters.")]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "mobile is required.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "mobile must be a valid 10 digit mobile number.")]
    public string? Mobile { get; set; }

    /// <summary>Optional ("" / null = none).</summary>
    [MaxLength(100, ErrorMessage = "email can be at most 100 characters.")]
    public string? Email { get; set; }

    /// <summary>1 = verified by OTP (saved as 0 for an empty value).</summary>
    [Range(0, 1, ErrorMessage = "isMobileVerified must be 1 or 0.")]
    public int? IsMobileVerified { get; set; }

    [Range(0, 1, ErrorMessage = "isEmailVerified must be 1 or 0.")]
    public int? IsEmailVerified { get; set; }

    /// <summary>6 digit pincodes, comma separated, e.g. "400601,400602" (empty = none).</summary>
    [MaxLength(500, ErrorMessage = "servicePincodes can be at most 500 characters.")]
    [RegularExpression(@"^\s*(\d{6}\s*(,\s*\d{6}\s*)*)?$", ErrorMessage = "servicePincodes must be 6 digit pincodes separated by commas.")]
    public string? ServicePincodes { get; set; }

    /// <summary>Optional ("" / null = none); saved in upper case.</summary>
    [MaxLength(15, ErrorMessage = "vehicleNumber can be at most 15 characters.")]
    public string? VehicleNumber { get; set; }

    /// <summary>1 = verified by the registration lookup (saved as 0 for an empty value).</summary>
    [Range(0, 1, ErrorMessage = "isVehicleVerified must be 1 or 0.")]
    public int? IsVehicleVerified { get; set; }

    [MaxLength(50, ErrorMessage = "idProof can be at most 50 characters.")]
    public string? IdProof { get; set; }

    [Range(1, 99, ErrorMessage = "maxVisitsPerDay must be between 1 and 99.")]
    public int? MaxVisitsPerDay { get; set; }

    /// <summary>dbo.FieldBoyShiftMaster id (getFieldBoyShiftMaster); null = no shift.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "shiftId must be a positive number.")]
    public int? ShiftId { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a value of only spaces is still empty.
        if (FieldBoyCode is not null && string.IsNullOrWhiteSpace(FieldBoyCode))
            yield return new ValidationResult("fieldBoyCode is required.", [nameof(FieldBoyCode)]);
        if (FullName is not null && string.IsNullOrWhiteSpace(FullName))
            yield return new ValidationResult("fullName is required.", [nameof(FullName)]);
        if (!string.IsNullOrWhiteSpace(Email) && !new EmailAddressAttribute().IsValid(Email.Trim()))
            yield return new ValidationResult("email is not a valid email address.", [nameof(Email)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateFieldBoyMaster (column "Result").</summary>
public enum FieldBoySaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateCode = -2,
    InvalidCenter = -3,
    InvalidShift = -4
}

/// <summary>Row returned by dbo.usp_CreateUpdateFieldBoyMaster: Result, FieldBoyId.</summary>
public class FieldBoySaveResultDto
{
    public FieldBoySaveStatus Result { get; set; }
    public int FieldBoyId { get; set; }
}

/// <summary>Query-string filters for GET /api/Admin/getFieldBoyShiftMaster (both optional).</summary>
public class FieldBoyShiftQueryDto
{
    [FromQuery(Name = "shiftId")]
    [Range(1, int.MaxValue, ErrorMessage = "shiftId must be a positive number.")]
    public int? ShiftId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetFieldBoyShiftMaster (times as "HH:mm").</summary>
public class FieldBoyShiftDto
{
    public int ShiftId { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateFieldBoyShift.
/// shiftId = 0 creates; &gt; 0 updates. Times are "HH:mm" (24 h), e.g. "06:00".
/// </summary>
public class CreateUpdateFieldBoyShiftDto
{
    [Required(ErrorMessage = "shiftId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "shiftId must be 0 (create) or a positive number (update).")]
    public int? ShiftId { get; set; }

    [Required(ErrorMessage = "startTime is required.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "startTime must be HH:mm (24 h), e.g. \"06:00\".")]
    public string? StartTime { get; set; }

    [Required(ErrorMessage = "endTime is required.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "endTime must be HH:mm (24 h), e.g. \"14:00\".")]
    public string? EndTime { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateFieldBoyShiftMaster (column "Result").</summary>
public enum FieldBoyShiftSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateTimes = -2,
    SameStartAndEnd = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateFieldBoyShiftMaster: Result, ShiftId.</summary>
public class FieldBoyShiftSaveResultDto
{
    public FieldBoyShiftSaveStatus Result { get; set; }
    public int ShiftId { get; set; }
}
