using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.RateListMaster;

/// <summary>
/// JSON body for POST /api/Admin/createUpdateRateListMaster.
/// rateListId = 0 creates a new rate list; rateListId &gt; 0 updates that rate list.
/// </summary>
public class CreateUpdateRateListMasterDto : IValidatableObject
{
    /// <summary>0 = create a new rate list, otherwise the id of the rate list to update.</summary>
    [Required(ErrorMessage = "rateListId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "rateListId must be 0 (create) or a positive number (update).")]
    public int? RateListId { get; set; }

    [Required(ErrorMessage = "rateListName is required.")]
    [MaxLength(100, ErrorMessage = "rateListName can be at most 100 characters.")]
    public string? RateListName { get; set; }

    /// <summary>The center (dbo.CenterMaster.centerId) the rate list belongs to.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a name of only spaces is still empty.
        if (RateListName is not null && string.IsNullOrWhiteSpace(RateListName))
            yield return new ValidationResult("rateListName is required.", ["rateListName"]);
    }
}
