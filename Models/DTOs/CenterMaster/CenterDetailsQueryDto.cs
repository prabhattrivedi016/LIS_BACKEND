using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/centerMaster.
/// Every property is optional; leave it out to skip that filter.
/// Filters combine (AND): any one, any two, or all three.
/// Example: /api/Admin/centerMaster?centerId=1&amp;isActive=1&amp;isHomeCenter=1
/// </summary>
public class CenterDetailsQueryDto
{
    /// <summary>Return only this center.</summary>
    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active centers only, 0 = inactive centers only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    /// <summary>1 = home centers only (no homeCenterId), 0 = collection centers only (have a homeCenterId).</summary>
    [FromQuery(Name = "isHomeCenter")]
    [Range(0, 1, ErrorMessage = "isHomeCenter must be 1 (home center) or 0 (collection center).")]
    public int? IsHomeCenter { get; set; }
}
