using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.RateListMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getRateListMaster.
/// Every filter is optional; leave them out to get every rate list.
/// Example: /api/Admin/getRateListMaster?centerId=1&amp;isActive=1
/// </summary>
public class RateListMasterQueryDto
{
    /// <summary>Return only this rate list.</summary>
    [FromQuery(Name = "rateListId")]
    [Range(1, int.MaxValue, ErrorMessage = "rateListId must be a positive number.")]
    public int? RateListId { get; set; }

    /// <summary>Return only the rate lists of this center.</summary>
    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active rate lists only, 0 = inactive rate lists only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
