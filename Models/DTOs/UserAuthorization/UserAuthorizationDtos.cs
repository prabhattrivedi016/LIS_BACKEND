using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.UserAuthorization;

/// <summary>Query string of GET /api/Admin/getUserRightMaster.</summary>
public class UserRightMasterQueryDto
{
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetUserRightMaster.</summary>
public class UserRightDto
{
    public int UserRightId { get; set; }
    public string? UserRightName { get; set; }
    public string? Description { get; set; }
    public int IsActive { get; set; }
}

/// <summary>
/// One grant list of User Authorization:
/// section = "roles" (roles the user / group can switch into), "pageAccess" (extra pages) or
/// "userRights"; typeId 1 = User Wise (targetId = userId), 2 = Group Wise (targetId = groupId);
/// roleId = the role pageAccess / userRights apply to, 0 = every role (always 0 for roles).
/// </summary>
public class UserAuthorizationKeyDto
{
    [FromQuery(Name = "section")]
    [Required(ErrorMessage = "section is required.")]
    [RegularExpression("^(roles|pageAccess|userRights)$",
        ErrorMessage = "section must be roles, pageAccess or userRights.")]
    public string? Section { get; set; }

    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [FromQuery(Name = "typeId")]
    [Required(ErrorMessage = "typeId is required.")]
    [Range(1, 2, ErrorMessage = "typeId must be 1 (User Wise) or 2 (Group Wise).")]
    public int? TypeId { get; set; }

    [FromQuery(Name = "targetId")]
    [Required(ErrorMessage = "targetId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "targetId must be a positive number.")]
    public int? TargetId { get; set; }

    [FromQuery(Name = "roleId")]
    [Range(0, int.MaxValue, ErrorMessage = "roleId must be 0 (every role) or a positive number.")]
    public int? RoleId { get; set; }
}

/// <summary>JSON body for POST /api/Admin/saveUserAuthorization: replaces one grant list.</summary>
public class SaveUserAuthorizationDto : UserAuthorizationKeyDto
{
    /// <summary>The granted role / sub menu / user right ids after the save (empty = none).</summary>
    [Required(ErrorMessage = "itemIds is required (an empty list removes every grant).")]
    public List<int>? ItemIds { get; set; }
}

/// <summary>Outcome codes of dbo.usp_SaveUserAuthorization.</summary>
public enum UserAuthorizationSaveStatus
{
    Saved = 1,
    InvalidCenter = -1,
    InvalidTarget = -2,
    InvalidRole = -3,
    UnknownItem = -4,
    InvalidSection = -5
}
