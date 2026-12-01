using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>
/// Query-string input for PATCH /api/Admin/updateCenterMasterStatus.
/// Example: /api/Admin/updateCenterMasterStatus?centerId=1&amp;isActive=0
/// </summary>
public class CenterStatusUpdateDto
{
    /// <summary>The center to update.</summary>
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = make active, 0 = make inactive.</summary>
    [FromQuery(Name = "isActive")]
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
