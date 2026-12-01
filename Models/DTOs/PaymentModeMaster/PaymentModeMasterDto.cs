namespace LisBackend.Models.DTOs.PaymentModeMaster;

/// <summary>
/// Result of dbo.usp_GetPaymentModeMaster. Dapper maps each SP column to the property
/// with the same name (case-insensitive), e.g. paymentModeId -> PaymentModeId.
/// </summary>
public class PaymentModeMasterDto
{
    public int PaymentModeId { get; set; }
    /// <summary>dbo.CenterMaster.centerId the payment mode belongs to.</summary>
    public int CenterId { get; set; }
    public string? PaymentModeName { get; set; }
    /// <summary>Pay type: dbo.PickListMaster.id (name = 'payModeType').</summary>
    public int PaymentModeTypeId { get; set; }
    /// <summary>Pick list text of paymentModeTypeId (Cash, Credit, ...).</summary>
    public string? PaymentModeTypeName { get; set; }
    /// <summary>1 = refund allowed, 0 = not allowed.</summary>
    public int IsRefundAllowed { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}
