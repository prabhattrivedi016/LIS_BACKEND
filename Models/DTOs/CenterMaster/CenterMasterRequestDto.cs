using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>Request body for creating or updating a center.</summary>
public class CenterMasterRequestDto
{
    [Required, MaxLength(250)]
    public string CenterName { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string CenterCode { get; set; } = string.Empty;

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(15)]
    public string? Contact { get; set; }

    public int? CenterType { get; set; }

    [MaxLength(200)]
    public string? ActiveInBranches { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    [MaxLength(10)]
    public string? Pincode { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Range(0, 1)]
    public int IsActive { get; set; } = 1;
}
