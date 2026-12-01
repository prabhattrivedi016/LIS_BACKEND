namespace LisBackend.Models.DTOs.UserMaster;

/// <summary>
/// One row from dbo.usp_GetUserMaster / dbo.usp_SearchUserMaster.
/// Property names match the SP column names (Dapper maps by name). No password hashes.
/// </summary>
public class UserMasterDto
{
    public int UserId { get; set; }
    public string? Name { get; set; }
    public string? UserName { get; set; }
    public string? Gender { get; set; }
    /// <summary>Date of birth, returned as a plain date ("yyyy-MM-dd").</summary>
    public DateOnly? Dob { get; set; }
    public string? Contact { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    /// <summary>true = user may be logged in on several devices at once.</summary>
    public bool IsMultiLogin { get; set; }
    /// <summary>Centers the user can log in to: comma separated center ids, e.g. "1,2,3".</summary>
    public string? ActiveInCenters { get; set; }
    public int LoginType { get; set; }
    /// <summary>PickListMaster value for LoginType (withoutOTP / withOTP).</summary>
    public string? LoginTypeName { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
    /// <summary>1 = the user has a profile password (the hash is never returned), 0 = none.</summary>
    public int HasProfilePassword { get; set; }
}
