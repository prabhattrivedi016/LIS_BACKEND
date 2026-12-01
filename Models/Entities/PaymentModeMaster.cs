namespace LisBackend.Models.Entities;

/// <summary>Maps to dbo.PaymentModeMaster.</summary>
public class PaymentModeMaster
{
    public int PaymentModeId { get; set; }
    public int CenterId { get; set; }
    public string PaymentModeName { get; set; } = string.Empty;
    /// <summary>Pay type: dbo.PickListMaster.id (name = 'payModeType').</summary>
    public int PaymentModeTypeId { get; set; }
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
