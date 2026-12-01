namespace LisBackend.Models.Entities;

/// <summary>Maps to dbo.CenterMaster.</summary>
public class CenterMaster
{
    public int CenterId { get; set; }
    public string? CenterName { get; set; }
    public string? CenterCode { get; set; }
    public string? Email { get; set; }
    public string? Contact { get; set; }
    public int? CenterType { get; set; }
    public int? HomeCenterId { get; set; }
    public string? ActiveInBranches { get; set; }
    public string? Address { get; set; }
    public string? Pincode { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int? IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public string? LastModifiedBy { get; set; }
    public Guid UniqueId { get; set; }
}
