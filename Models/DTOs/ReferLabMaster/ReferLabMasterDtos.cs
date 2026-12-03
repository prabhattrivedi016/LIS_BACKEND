using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.ReferLabMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getReferLabMaster. Every filter is optional.
/// centerId = that center's refer labs.
/// </summary>
public class ReferLabMasterQueryDto
{
    [FromQuery(Name = "referLabId")]
    [Range(1, int.MaxValue, ErrorMessage = "referLabId must be a positive number.")]
    public int? ReferLabId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetReferLabMaster.</summary>
public class ReferLabMasterDto
{
    public int ReferLabId { get; set; }
    public int CenterId { get; set; }
    public string? ReferLabName { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public string? Address { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateReferLabMaster.
/// referLabId = 0 creates; &gt; 0 updates that refer lab (its center is kept).
/// </summary>
public class CreateUpdateReferLabMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "referLabId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "referLabId must be 0 (create) or a positive number (update).")]
    public int? ReferLabId { get; set; }

    /// <summary>The center the refer lab belongs to (the logged-in center).</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "referLabName is required.")]
    [MaxLength(150, ErrorMessage = "referLabName can be at most 150 characters.")]
    public string? ReferLabName { get; set; }

    [MaxLength(100, ErrorMessage = "contactPerson can be at most 100 characters.")]
    public string? ContactPerson { get; set; }

    /// <summary>Optional 10 digit mobile number (starts with 6-9).</summary>
    [RegularExpression(@"^([6-9]\d{9})?$", ErrorMessage = "contactNumber must be a valid 10 digit mobile number.")]
    public string? ContactNumber { get; set; }

    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReferLabName is not null && string.IsNullOrWhiteSpace(ReferLabName))
            yield return new ValidationResult("referLabName is required.", [nameof(ReferLabName)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateReferLabMaster (column "Result").</summary>
public enum ReferLabSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateReferLabMaster: Result, ReferLabId.</summary>
public class ReferLabSaveResultDto
{
    public ReferLabSaveStatus Result { get; set; }
    public int ReferLabId { get; set; }
}
