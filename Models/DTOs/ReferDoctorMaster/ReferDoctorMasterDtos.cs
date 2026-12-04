using LisBackend.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.ReferDoctorMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getReferDoctorMaster. Every filter is optional.
/// centerId = that center's refer doctors.
/// </summary>
public class ReferDoctorMasterQueryDto
{
    [FromQuery(Name = "referDoctorId")]
    [Range(1, int.MaxValue, ErrorMessage = "referDoctorId must be a positive number.")]
    public int? ReferDoctorId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetReferDoctorMaster.</summary>
public class ReferDoctorMasterDto
{
    public int ReferDoctorId { get; set; }
    public int CenterId { get; set; }
    public int TitleId { get; set; }
    public string? Title { get; set; }
    public string? DoctorName { get; set; }
    public string? Contact { get; set; }
    public string? ClinicName { get; set; }
    public string? Address { get; set; }
    /// <summary>dbo.ProMaster id (null = no PRO).</summary>
    public int? ProId { get; set; }
    public string? ProName { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateReferDoctorMaster.
/// referDoctorId = 0 creates; &gt; 0 updates that refer doctor (its center is kept).
/// </summary>
public class CreateUpdateReferDoctorMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "referDoctorId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "referDoctorId must be 0 (create) or a positive number (update).")]
    public int? ReferDoctorId { get; set; }

    /// <summary>The center the refer doctor belongs to (the logged-in center).</summary>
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

    /// <summary>Optional, 10 digits.</summary>
    [RegularExpression(@"^(\d{10})?$", ErrorMessage = "contact must be a 10 digit number.")]
    public string? Contact { get; set; }

    [MaxLength(150, ErrorMessage = "clinicName can be at most 150 characters.")]
    public string? ClinicName { get; set; }

    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    /// <summary>A PRO of the same center (getProMaster); null = none.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "proId must be a positive number.")]
    public int? ProId { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DoctorName is not null && string.IsNullOrWhiteSpace(DoctorName))
            yield return new ValidationResult("doctorName is required.", [nameof(DoctorName)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateReferDoctorMaster (column "Result").</summary>
public enum ReferDoctorSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    InvalidCenter = -2,
    InvalidTitle = -3,
    InvalidPro = -4,
    /// <summary>Same doctorName + contact as another refer doctor of the center (409).</summary>
    DuplicateNameContact = -5
}

/// <summary>Row returned by dbo.usp_CreateUpdateReferDoctorMaster: Result, ReferDoctorId.</summary>
public class ReferDoctorSaveResultDto
{
    public ReferDoctorSaveStatus Result { get; set; }
    public int ReferDoctorId { get; set; }
}

/// <summary>
/// JSON body for QUERY /api/Admin/searchReferDoctorMaster. Every filter is optional.
/// centerId = that center's refer doctors; doctorName, contact, clinicName = contains;
/// proId, isActive = exact; fromDate / toDate filter on createdOn.
/// </summary>
public class SearchReferDoctorMasterQueryDto : CreatedOnSearchDto
{
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [MaxLength(100, ErrorMessage = "doctorName can be at most 100 characters.")]
    public string? DoctorName { get; set; }

    [MaxLength(10, ErrorMessage = "contact can be at most 10 characters.")]
    public string? Contact { get; set; }

    [MaxLength(150, ErrorMessage = "clinicName can be at most 150 characters.")]
    public string? ClinicName { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "proId must be a positive number.")]
    public int? ProId { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
