using LisBackend.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.RoleMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getRoleMaster.
/// Every filter is optional; leave them out to get every role.
/// centerId = roles created in that center or active in it (mappingCenters).
/// Example: /api/Admin/getRoleMaster?centerId=1&amp;isActive=1
/// </summary>
public class RoleMasterQueryDto
{
    [FromQuery(Name = "roleId")]
    [Range(1, int.MaxValue, ErrorMessage = "roleId must be a positive number.")]
    public int? RoleId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active roles only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetRoleMaster (Dapper maps columns by name).</summary>
public class RoleMasterDto
{
    public int RoleId { get; set; }
    /// <summary>The center (branch) the role was created in.</summary>
    public int CenterId { get; set; }
    public string? RoleName { get; set; }
    /// <summary>dbo.CenterMaster ids the role is active in, comma separated, e.g. "1,4".</summary>
    public string? MappingCenters { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public int FaIconId { get; set; }
    public string? FaIconName { get; set; }
    /// <summary>The icon's image file name in the frontend (e.g. "lab.webp").</summary>
    public string? FaIconClass { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateRole.
/// roleId = 0 creates a new role; roleId &gt; 0 updates that role.
/// </summary>
public class CreateUpdateRoleMasterDto : IValidatableObject
{
    private const string IdList = @"^\s*(\d{1,9}\s*(,\s*\d{1,9}\s*)*)?$";

    [Required(ErrorMessage = "roleId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "roleId must be 0 (create) or a positive number (update).")]
    public int? RoleId { get; set; }

    /// <summary>The center the role is created in (the logged-in branch); kept as is on update.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "roleName is required.")]
    [MaxLength(50, ErrorMessage = "roleName can be at most 50 characters.")]
    public string? RoleName { get; set; }

    /// <summary>Center ids the role is active in, comma separated, e.g. "1,4" (empty = none).</summary>
    [MaxLength(1000, ErrorMessage = "mappingCenters can be at most 1000 characters.")]
    [RegularExpression(IdList, ErrorMessage = "mappingCenters must be comma separated center ids, e.g. \"1,4\".")]
    public string? MappingCenters { get; set; }

    /// <summary>dbo.FaIconMaster.faIconId (options from getFaIconMaster).</summary>
    [Required(ErrorMessage = "faIconId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "faIconId must be a positive number.")]
    public int? FaIconId { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a value of only spaces is still empty.
        if (RoleName is not null && string.IsNullOrWhiteSpace(RoleName))
            yield return new ValidationResult("roleName is required.", ["roleName"]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateRoleMaster (column "Result").</summary>
public enum RoleSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3,
    InvalidIcon = -4,
    UnknownMappingCenter = -5
}

/// <summary>Row returned by dbo.usp_CreateUpdateRoleMaster: Result, RoleId.</summary>
public class RoleSaveResultDto
{
    public RoleSaveStatus Result { get; set; }
    public int RoleId { get; set; }
}

/// <summary>Query-string filter for GET /api/Admin/getFaIconMaster.</summary>
public class FaIconMasterQueryDto
{
    /// <summary>1 = active icons only (the Role Icon picker), 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetFaIconMaster.</summary>
public class FaIconMasterDto
{
    public int FaIconId { get; set; }
    public string? FaIconName { get; set; }
    /// <summary>The icon's image file name in the frontend (e.g. "lab.webp").</summary>
    public string? FaIconClass { get; set; }
    public int IsActive { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>Query string of GET /api/User/getUserRoles: the branch whose roles are wanted.</summary>
public class UserRolesQueryDto
{
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }
}

/// <summary>Row of dbo.usp_GetUserRoles: a role the user can pick in the branch (header role picker).</summary>
public class UserRoleDto
{
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public int FaIconId { get; set; }
    public string? FaIconName { get; set; }
    /// <summary>The icon's image file name in the frontend (e.g. "lab.webp").</summary>
    public string? FaIconClass { get; set; }
}

/// <summary>
/// JSON body for QUERY /api/Admin/searchRoleMaster. Every filter is optional.
/// roleName = contains; centerId = roles created in that center or active in it; isActive = exact;
/// fromDate / toDate filter on createdOn.
/// </summary>
public class SearchRoleMasterQueryDto : CreatedOnSearchDto
{
    [MaxLength(50, ErrorMessage = "roleName can be at most 50 characters.")]
    public string? RoleName { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
