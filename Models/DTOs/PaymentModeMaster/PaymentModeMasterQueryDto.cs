using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.PaymentModeMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getPaymentModeMaster.
/// Every filter is optional; leave them out to get every payment mode.
/// Example: /api/Admin/getPaymentModeMaster?centerId=1&amp;isActive=1
/// </summary>
public class PaymentModeMasterQueryDto
{
    /// <summary>Return only this payment mode.</summary>
    [FromQuery(Name = "paymentModeId")]
    [Range(1, int.MaxValue, ErrorMessage = "paymentModeId must be a positive number.")]
    public int? PaymentModeId { get; set; }

    /// <summary>Return only the payment modes of this center.</summary>
    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active payment modes only, 0 = inactive payment modes only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
