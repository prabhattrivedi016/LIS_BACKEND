using LisBackend.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.UserGroupMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getUserGroupMaster. Every filter is optional.
/// centerId = that center's groups.
/// </summary>
public class UserGroupMasterQueryDto
{
    [FromQuery(Name = "groupId")]
    [Range(1, int.MaxValue, ErrorMessage = "groupId must be a positive number.")]
    public int? GroupId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetUserGroupMaster.</summary>
public class UserGroupMasterDto
{
    public int GroupId { get; set; }
    public int CenterId { get; set; }
    public string? GroupName { get; set; }
    public int IsActive { get; set; }
    /// <summary>The group's users (UserMaster ids), comma separated, e.g. "1,4"; null = none.</summary>
    public string? MappedUserIds { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateUserGroup.
/// groupId = 0 creates a group; groupId &gt; 0 updates that group (its center is kept).
/// </summary>
public class CreateUpdateUserGroupDto : IValidatableObject
{
    [Required(ErrorMessage = "groupId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "groupId must be 0 (create) or a positive number (update).")]
    public int? GroupId { get; set; }

    /// <summary>The center the group belongs to (the logged-in center).</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "groupName is required.")]
    [MaxLength(50, ErrorMessage = "groupName can be at most 50 characters.")]
    public string? GroupName { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (GroupName is not null && string.IsNullOrWhiteSpace(GroupName))
            yield return new ValidationResult("groupName is required.", [nameof(GroupName)]);
    }
}

/// <summary>
/// JSON body for POST /api/Admin/saveUserGroupMapping: the group's users after the save
/// (replaces the current mapping; empty = no users).
/// </summary>
public class SaveUserGroupMappingDto
{
    [Required(ErrorMessage = "groupId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "groupId must be a positive number.")]
    public int? GroupId { get; set; }

    /// <summary>UserMaster ids, comma separated, e.g. "1,4" (empty / null = unmap everyone).</summary>
    [RegularExpression(@"^\s*(\d{1,9}\s*(,\s*\d{1,9}\s*)*)?$", ErrorMessage = "userIds must be comma separated user ids, e.g. \"1,4\".")]
    public string? UserIds { get; set; }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateUserGroupMaster (column "Result").</summary>
public enum UserGroupSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3
}

/// <summary>Outcome codes returned by dbo.usp_SaveUserGroupMapping (column "Result").</summary>
public enum UserGroupMappingStatus
{
    Saved = 1,
    GroupNotFound = -1,
    UnknownUser = -2
}

/// <summary>Row returned by usp_CreateUpdateUserGroupMaster: Result, GroupId.</summary>
public class UserGroupSaveResultDto
{
    public UserGroupSaveStatus Result { get; set; }
    public int GroupId { get; set; }
}

/// <summary>Row returned by usp_SaveUserGroupMapping: Result, GroupId.</summary>
public class UserGroupMappingResultDto
{
    public UserGroupMappingStatus Result { get; set; }
    public int GroupId { get; set; }
}

/// <summary>
/// JSON body for QUERY /api/Admin/searchUserGroupMaster. Every filter is optional.
/// centerId = that center's groups; groupName = contains; userId = groups the user is mapped to;
/// isActive = exact; fromDate / toDate filter on createdOn.
/// </summary>
public class SearchUserGroupMasterQueryDto : CreatedOnSearchDto
{
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [MaxLength(50, ErrorMessage = "groupName can be at most 50 characters.")]
    public string? GroupName { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "userId must be a positive number.")]
    public int? UserId { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
