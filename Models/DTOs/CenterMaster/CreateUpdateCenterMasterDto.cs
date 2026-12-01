using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>
/// JSON body for POST /api/Admin/createUpdateCenterMaster.
/// centerId = 0 creates a new center; centerId &gt; 0 updates that center.
/// </summary>
public class CreateUpdateCenterMasterDto
{
    /// <summary>0 = create a new center, otherwise the id of the center to update.</summary>
    [Required(ErrorMessage = "centerId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "centerId must be 0 (create) or a positive number (update).")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "centerName is required.")]
    [MaxLength(250, ErrorMessage = "centerName can be at most 250 characters.")]
    public string? CenterName { get; set; }

    [Required(ErrorMessage = "centerCode is required.")]
    [MaxLength(10, ErrorMessage = "centerCode can be at most 10 characters.")]
    public string? CenterCode { get; set; }

    [EmailAddress(ErrorMessage = "email is not a valid email address.")]
    [MaxLength(200, ErrorMessage = "email can be at most 200 characters.")]
    public string? Email { get; set; }

    [MaxLength(15, ErrorMessage = "contact can be at most 15 characters.")]
    public string? Contact { get; set; }

    public int? CenterType { get; set; }

    /// <summary>Collection center: id of its home center. Leave null for a home center.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "homeCenterId must be a positive number.")]
    public int? HomeCenterId { get; set; }

    [MaxLength(200, ErrorMessage = "activeInBranches can be at most 200 characters.")]
    public string? ActiveInBranches { get; set; }

    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    [MaxLength(10, ErrorMessage = "pincode can be at most 10 characters.")]
    public string? Pincode { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
