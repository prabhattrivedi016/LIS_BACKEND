namespace LisBackend.Models.Entities;

/// <summary>Maps to dbo.RateListMaster.</summary>
public class RateListMaster
{
    public int RateListId { get; set; }
    public string RateListName { get; set; } = string.Empty;
    public int? CenterId { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}
