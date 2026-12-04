using LisBackend.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.DoctorMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getDoctorMaster. Every filter is optional.
/// centerId = doctors created in that center or active in it (activeInCenters).
/// </summary>
public class DoctorMasterQueryDto
{
    [FromQuery(Name = "doctorId")]
    [Range(1, int.MaxValue, ErrorMessage = "doctorId must be a positive number.")]
    public int? DoctorId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetDoctorMaster (no password hash).</summary>
public class DoctorMasterDto
{
    public int DoctorId { get; set; }
    /// <summary>The center the doctor was created in.</summary>
    public int CenterId { get; set; }
    public int TitleId { get; set; }
    public string? Title { get; set; }
    public string? DoctorName { get; set; }
    public string? Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string? Contact { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int SpecializationId { get; set; }
    public string? Specialization { get; set; }
    public int DepartmentId { get; set; }
    public string? Department { get; set; }
    public int CanApproveLabReport { get; set; }
    public int IsActive { get; set; }
    /// <summary>SendReportCopyMaster ids, comma separated, e.g. "1,3".</summary>
    public string? SendReportCopyVia { get; set; }
    /// <summary>Base64 data URL.</summary>
    public string? DoctorPhoto { get; set; }
    /// <summary>Base64 data URL.</summary>
    public string? DoctorSignature { get; set; }
    /// <summary>CenterMaster ids, comma separated, e.g. "1,4".</summary>
    public string? ActiveInCenters { get; set; }
    public int IsCreateLogin { get; set; }
    public string? UserName { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateDoctorMaster.
/// doctorId = 0 creates a doctor; doctorId &gt; 0 updates that doctor.
/// </summary>
public class CreateUpdateDoctorMasterDto : IValidatableObject
{
    private const string IdList = @"^\s*(\d{1,9}\s*(,\s*\d{1,9}\s*)*)?$";
    // a base64 image is ~1.37x the file; the frontend allows 1 MB files
    private const int MaxImageLength = 2_000_000;

    [Required(ErrorMessage = "doctorId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "doctorId must be 0 (create) or a positive number (update).")]
    public int? DoctorId { get; set; }

    /// <summary>The center the doctor is created in (the logged-in center); kept as is on update.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>PickListMaster id of the title (getPickListMaster?fieldName=title).</summary>
    [Required(ErrorMessage = "titleId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "titleId must be a positive number.")]
    public int? TitleId { get; set; }

    [Required(ErrorMessage = "doctorName is required.")]
    [MaxLength(100, ErrorMessage = "doctorName can be at most 100 characters.")]
    public string? DoctorName { get; set; }

    /// <summary>A value of the gender pick list (getPickListMaster?fieldName=gender).</summary>
    [Required(ErrorMessage = "gender is required.")]
    [MaxLength(10, ErrorMessage = "gender can be at most 10 characters.")]
    public string? Gender { get; set; }

    /// <summary>Date of birth (yyyy-MM-dd), optional, not in the future.</summary>
    public DateOnly? Dob { get; set; }

    [Required(ErrorMessage = "contact is required.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "contact must be a 10 digit number.")]
    public string? Contact { get; set; }

    [EmailAddress(ErrorMessage = "email is not a valid email address.")]
    [MaxLength(150, ErrorMessage = "email can be at most 150 characters.")]
    public string? Email { get; set; }

    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    /// <summary>DoctorSpecializationMaster id (getDoctorSpecializationMaster).</summary>
    [Required(ErrorMessage = "specializationId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "specializationId must be a positive number.")]
    public int? SpecializationId { get; set; }

    /// <summary>DoctorDepartmentMaster id (getDoctorDepartmentMaster).</summary>
    [Required(ErrorMessage = "departmentId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "departmentId must be a positive number.")]
    public int? DepartmentId { get; set; }

    /// <summary>1 = yes, 0 = no (default).</summary>
    [Range(0, 1, ErrorMessage = "canApproveLabReport must be 1 (yes) or 0 (no).")]
    public int? CanApproveLabReport { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    /// <summary>SendReportCopyMaster ids, comma separated, e.g. "1,3" (empty = none).</summary>
    [MaxLength(500, ErrorMessage = "sendReportCopyVia can be at most 500 characters.")]
    [RegularExpression(IdList, ErrorMessage = "sendReportCopyVia must be comma separated ids, e.g. \"1,3\".")]
    public string? SendReportCopyVia { get; set; }

    /// <summary>Base64 data URL of the photo (null / empty = none).</summary>
    [MaxLength(MaxImageLength, ErrorMessage = "doctorPhoto is too large (max 1 MB image).")]
    public string? DoctorPhoto { get; set; }

    /// <summary>Base64 data URL of the signature (null / empty = none).</summary>
    [MaxLength(MaxImageLength, ErrorMessage = "doctorSignature is too large (max 1 MB image).")]
    public string? DoctorSignature { get; set; }

    /// <summary>Center ids the doctor is active in, comma separated, e.g. "1,4" (empty = none).</summary>
    [MaxLength(1000, ErrorMessage = "activeInCenters can be at most 1000 characters.")]
    [RegularExpression(IdList, ErrorMessage = "activeInCenters must be comma separated center ids, e.g. \"1,4\".")]
    public string? ActiveInCenters { get; set; }

    /// <summary>1 = the doctor gets a login (userName + password), 0 = none.</summary>
    [Range(0, 1, ErrorMessage = "isCreateLogin must be 1 or 0.")]
    public int? IsCreateLogin { get; set; }

    [MaxLength(50, ErrorMessage = "userName can be at most 50 characters.")]
    [RegularExpression(@"^\S*$", ErrorMessage = "userName can't contain spaces.")]
    public string? UserName { get; set; }

    /// <summary>Required for a new login. On update, leave empty to keep the current password.</summary>
    [MaxLength(50, ErrorMessage = "password can be at most 50 characters.")]
    public string? Password { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DoctorName is not null && string.IsNullOrWhiteSpace(DoctorName))
            yield return new ValidationResult("doctorName is required.", [nameof(DoctorName)]);

        if (Dob.HasValue && Dob.Value > DateOnly.FromDateTime(DateTime.Today))
            yield return new ValidationResult("dob can't be in the future.", [nameof(Dob)]);

        if (IsCreateLogin == 1 && string.IsNullOrWhiteSpace(UserName))
            yield return new ValidationResult("userName is required when isCreateLogin is 1.", [nameof(UserName)]);

        if (IsCreateLogin == 1 && DoctorId == 0 && string.IsNullOrEmpty(Password))
            yield return new ValidationResult("password is required when creating a doctor login.", [nameof(Password)]);

        if (!string.IsNullOrEmpty(Password) && Password.Length < 6)
            yield return new ValidationResult("password must be at least 6 characters.", [nameof(Password)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateDoctorMaster (column "Result").</summary>
public enum DoctorSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateUserName = -2,
    InvalidCenter = -3,
    InvalidTitle = -4,
    InvalidGender = -5,
    InvalidSpecialization = -6,
    InvalidDepartment = -7,
    UnknownSendReportCopy = -8,
    UnknownActiveCenter = -9,
    PasswordRequired = -10,
    /// <summary>Same doctorName + contact as another doctor of the center (409).</summary>
    DuplicateNameContact = -11
}

/// <summary>Row returned by dbo.usp_CreateUpdateDoctorMaster: Result, DoctorId.</summary>
public class DoctorSaveResultDto
{
    public DoctorSaveStatus Result { get; set; }
    public int DoctorId { get; set; }
}

/// <summary>
/// JSON body for QUERY /api/Admin/searchDoctorMaster. Every filter is optional.
/// centerId = doctors created in that center or active in it; doctorName, contact, email = contains;
/// gender, specializationId, departmentId, isActive = exact; fromDate / toDate filter on createdOn.
/// </summary>
public class SearchDoctorMasterQueryDto : CreatedOnSearchDto
{
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [MaxLength(100, ErrorMessage = "doctorName can be at most 100 characters.")]
    public string? DoctorName { get; set; }

    [MaxLength(10, ErrorMessage = "contact can be at most 10 characters.")]
    public string? Contact { get; set; }

    [MaxLength(150, ErrorMessage = "email can be at most 150 characters.")]
    public string? Email { get; set; }

    [MaxLength(10, ErrorMessage = "gender can be at most 10 characters.")]
    public string? Gender { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "specializationId must be a positive number.")]
    public int? SpecializationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "departmentId must be a positive number.")]
    public int? DepartmentId { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
