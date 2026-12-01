using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.PaymentModeMaster;

/// <summary>
/// JSON body for POST /api/Admin/createUpdatePaymentModeMaster.
/// paymentModeId = 0 creates a new payment mode; paymentModeId &gt; 0 updates that payment mode.
/// </summary>
public class CreateUpdatePaymentModeMasterDto : IValidatableObject
{
    /// <summary>0 = create a new payment mode, otherwise the id of the payment mode to update.</summary>
    [Required(ErrorMessage = "paymentModeId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "paymentModeId must be 0 (create) or a positive number (update).")]
    public int? PaymentModeId { get; set; }

    /// <summary>The center (dbo.CenterMaster.centerId) the payment mode belongs to.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "paymentModeName is required.")]
    [MaxLength(100, ErrorMessage = "paymentModeName can be at most 100 characters.")]
    public string? PaymentModeName { get; set; }

    /// <summary>Pay type: dbo.PickListMaster.id (getPickListMaster?fieldName=payModeType).</summary>
    [Required(ErrorMessage = "paymentModeTypeId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "paymentModeTypeId must be a positive number.")]
    public int? PaymentModeTypeId { get; set; }

    /// <summary>1 = refund allowed, 0 = not allowed.</summary>
    [Required(ErrorMessage = "isRefundAllowed is required.")]
    [Range(0, 1, ErrorMessage = "isRefundAllowed must be 1 (allowed) or 0 (not allowed).")]
    public int? IsRefundAllowed { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a name of only spaces is still empty.
        if (PaymentModeName is not null && string.IsNullOrWhiteSpace(PaymentModeName))
            yield return new ValidationResult("paymentModeName is required.", ["paymentModeName"]);
    }
}
