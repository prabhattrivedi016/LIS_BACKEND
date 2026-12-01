namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>
/// Result of dbo.usp_GetCenterDetails. Dapper maps each SP column to the property
/// with the same name (case-insensitive), e.g. centerId -> CenterId.
/// </summary>
public class CenterDetailsDto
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
    /// <summary>userName of the logged-in user who created the center.</summary>
    public string? CreatedBy { get; set; }
    /// <summary>userName of the logged-in user who last changed the center.</summary>
    public string? LastModifiedBy { get; set; }
    public Guid UniqueId { get; set; }
}
