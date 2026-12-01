namespace LisBackend.Models.Entities;

/// <summary>Maps to dbo.UserMaster. Password hashes are never returned by the API.</summary>
public class UserMaster
{
    public int UserId { get; set; }
    public string? Name { get; set; }
    public string? UserName { get; set; }
    public string? Gender { get; set; }
    public DateTime? Dob { get; set; }
    public string? Contact { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public bool IsMultiLogin { get; set; }
    /// <summary>Centers the user can log in to: comma separated center ids, e.g. "1,2,3".</summary>
    public string? ActiveInCenters { get; set; }
    public string? PasswordHash { get; set; }
    public string? ProfilePasswordHash { get; set; }
    public int LoginType { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public string? IpAddress { get; set; }
    public Guid UniqueId { get; set; }
}
