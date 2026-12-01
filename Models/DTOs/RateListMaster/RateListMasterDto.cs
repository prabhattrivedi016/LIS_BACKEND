namespace LisBackend.Models.DTOs.RateListMaster;

/// <summary>
/// Result of dbo.usp_GetRateListMaster. Dapper maps each SP column to the property
/// with the same name (case-insensitive), e.g. rateListId -> RateListId.
/// </summary>
public class RateListMasterDto
{
    public int RateListId { get; set; }
    public string? RateListName { get; set; }
    /// <summary>dbo.CenterMaster.centerId the rate list belongs to (null for rows made before centers were added).</summary>
    public int? CenterId { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}
