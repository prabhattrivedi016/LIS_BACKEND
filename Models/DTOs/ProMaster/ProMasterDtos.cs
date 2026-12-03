using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.ProMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getProMaster. Every filter is optional.
/// centerId = that center's PROs.
/// </summary>
public class ProMasterQueryDto
{
    [FromQuery(Name = "proId")]
    [Range(1, int.MaxValue, ErrorMessage = "proId must be a positive number.")]
    public int? ProId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetProMaster.</summary>
public class ProMasterDto
{
    public int ProId { get; set; }
    public int CenterId { get; set; }
    public string? ProName { get; set; }
    public string? Contact { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateProMaster.
/// proId = 0 creates a PRO; proId &gt; 0 updates that PRO (its center is kept).
/// </summary>
public class CreateUpdateProMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "proId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "proId must be 0 (create) or a positive number (update).")]
    public int? ProId { get; set; }

    /// <summary>The center the PRO belongs to (the logged-in center).</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "proName is required.")]
    [MaxLength(100, ErrorMessage = "proName can be at most 100 characters.")]
    public string? ProName { get; set; }

    [Required(ErrorMessage = "contact is required.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "contact must be a 10 digit number.")]
    public string? Contact { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ProName is not null && string.IsNullOrWhiteSpace(ProName))
            yield return new ValidationResult("proName is required.", [nameof(ProName)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateProMaster (column "Result").</summary>
public enum ProSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateProMaster: Result, ProId.</summary>
public class ProSaveResultDto
{
    public ProSaveStatus Result { get; set; }
    public int ProId { get; set; }
}
