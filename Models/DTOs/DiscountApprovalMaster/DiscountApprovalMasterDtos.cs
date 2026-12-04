using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.DiscountApprovalMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getDiscountApprovalMaster. Every filter is optional.
/// centerId = the discount approvals mapped to that center.
/// </summary>
public class DiscountApprovalMasterQueryDto
{
    [FromQuery(Name = "discountApprovalId")]
    [Range(1, int.MaxValue, ErrorMessage = "discountApprovalId must be a positive number.")]
    public int? DiscountApprovalId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetDiscountApprovalMaster.</summary>
public class DiscountApprovalMasterDto
{
    public int DiscountApprovalId { get; set; }
    public string? DiscountApprovalName { get; set; }
    public int IsActive { get; set; }

    /// <summary>The SP's comma-separated "centerIds" column (sent as the <see cref="CenterIdList"/> array).</summary>
    [JsonIgnore]
    public string? CenterIds { get; set; }

    /// <summary>The mapped centers (dbo.DiscountApprovalCenterMapping).</summary>
    [JsonPropertyName("centerIds")]
    public IEnumerable<int> CenterIdList =>
        (CenterIds ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse);

    /// <summary>The mapped centers' names, comma-separated.</summary>
    public string? CenterNames { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateDiscountApprovalMaster.
/// discountApprovalId = 0 creates; &gt; 0 updates. centerIds replaces the whole center mapping.
/// </summary>
public class CreateUpdateDiscountApprovalMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "discountApprovalId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "discountApprovalId must be 0 (create) or a positive number (update).")]
    public int? DiscountApprovalId { get; set; }

    [Required(ErrorMessage = "discountApprovalName is required.")]
    [MaxLength(100, ErrorMessage = "discountApprovalName can be at most 100 characters.")]
    public string? DiscountApprovalName { get; set; }

    /// <summary>The centers it applies to ("Map in Centers"); at least one.</summary>
    [Required(ErrorMessage = "centerIds is required.")]
    [MinLength(1, ErrorMessage = "Select at least one center.")]
    public List<int>? CenterIds { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DiscountApprovalName is not null && string.IsNullOrWhiteSpace(DiscountApprovalName))
            yield return new ValidationResult("discountApprovalName is required.", [nameof(DiscountApprovalName)]);

        if (CenterIds is not null && CenterIds.Any(id => id <= 0))
            yield return new ValidationResult("centerIds must be positive numbers.", [nameof(CenterIds)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateDiscountApprovalMaster (column "Result").</summary>
public enum DiscountApprovalSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateDiscountApprovalMaster: Result, DiscountApprovalId.</summary>
public class DiscountApprovalSaveResultDto
{
    public DiscountApprovalSaveStatus Result { get; set; }
    public int DiscountApprovalId { get; set; }
}
