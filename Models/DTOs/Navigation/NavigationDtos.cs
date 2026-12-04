using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.Navigation;

/// <summary>Query string of GET /api/Admin/getFaIconList.</summary>
public class FaIconListQueryDto
{
    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetFaIconList: a Font Awesome icon for a navigation tab.</summary>
public class FaIconListDto
{
    public int Id { get; set; }
    public string? IconName { get; set; }
    /// <summary>The Font Awesome class, e.g. "fa-solid fa-gear".</summary>
    public string? IconClass { get; set; }
    public int IsActive { get; set; }
}

/// <summary>Query string of GET /api/Admin/getNavigationTabMaster. Every filter is optional.</summary>
public class NavigationTabQueryDto
{
    [FromQuery(Name = "tabId")]
    [Range(1, int.MaxValue, ErrorMessage = "tabId must be a positive number.")]
    public int? TabId { get; set; }

    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetNavigationTabMaster (Tab Ordering order).</summary>
public class NavigationTabDto
{
    public int TabId { get; set; }
    public string? TabName { get; set; }
    public int FaIconId { get; set; }
    public string? IconName { get; set; }
    public string? IconClass { get; set; }
    public int SequenceNo { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public string? IpAddress { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateNavigationTabMaster.
/// tabId = 0 creates (added as the last tab); &gt; 0 updates that tab.
/// </summary>
public class CreateUpdateNavigationTabDto : IValidatableObject
{
    [Required(ErrorMessage = "tabId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "tabId must be 0 (create) or a positive number (update).")]
    public int? TabId { get; set; }

    [Required(ErrorMessage = "tabName is required.")]
    [MaxLength(30, ErrorMessage = "tabName can be at most 30 characters.")]
    public string? TabName { get; set; }

    /// <summary>An active icon from getFaIconList.</summary>
    [Required(ErrorMessage = "faIconId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "faIconId must be a positive number.")]
    public int? FaIconId { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TabName is not null && string.IsNullOrWhiteSpace(TabName))
            yield return new ValidationResult("tabName is required.", [nameof(TabName)]);
    }
}

/// <summary>Outcome codes of dbo.usp_CreateUpdateNavigationTabMaster.</summary>
public enum NavigationTabSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidIcon = -3
}

public class NavigationTabSaveResultDto
{
    public NavigationTabSaveStatus Result { get; set; }
    public int TabId { get; set; }
}

/// <summary>Query string of GET /api/Admin/getNavigationSubMenuMaster. Every filter is optional.</summary>
public class NavigationSubMenuQueryDto
{
    [FromQuery(Name = "subMenuId")]
    [Range(1, int.MaxValue, ErrorMessage = "subMenuId must be a positive number.")]
    public int? SubMenuId { get; set; }

    [FromQuery(Name = "tabId")]
    [Range(1, int.MaxValue, ErrorMessage = "tabId must be a positive number.")]
    public int? TabId { get; set; }

    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetNavigationSubMenuMaster (Tab, then SubMenu Ordering order).</summary>
public class NavigationSubMenuDto
{
    public int SubMenuId { get; set; }
    public int TabId { get; set; }
    public string? TabName { get; set; }
    public string? TabIconClass { get; set; }
    public string? SubMenuName { get; set; }
    public string? Url { get; set; }
    public int SequenceNo { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public string? IpAddress { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateNavigationSubMenuMaster.
/// subMenuId = 0 creates (added as the last sub menu of its tab); &gt; 0 updates.
/// </summary>
public class CreateUpdateNavigationSubMenuDto : IValidatableObject
{
    [Required(ErrorMessage = "subMenuId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "subMenuId must be 0 (create) or a positive number (update).")]
    public int? SubMenuId { get; set; }

    [Required(ErrorMessage = "tabId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "tabId must be a positive number.")]
    public int? TabId { get; set; }

    [Required(ErrorMessage = "subMenuName is required.")]
    [MaxLength(50, ErrorMessage = "subMenuName can be at most 50 characters.")]
    public string? SubMenuName { get; set; }

    /// <summary>The page's route, shown in the browser as it is, e.g. "/centerMaster" (starts with /; letters, numbers, - _).</summary>
    [Required(ErrorMessage = "url is required.")]
    [MaxLength(100, ErrorMessage = "url can be at most 100 characters.")]
    [RegularExpression(@"^(/[A-Za-z0-9_-]+)+$", ErrorMessage = "url must be a route like /centerMaster (letters, numbers, - _).")]
    public string? Url { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SubMenuName is not null && string.IsNullOrWhiteSpace(SubMenuName))
            yield return new ValidationResult("subMenuName is required.", [nameof(SubMenuName)]);
    }
}

/// <summary>Outcome codes of dbo.usp_CreateUpdateNavigationSubMenuMaster.</summary>
public enum NavigationSubMenuSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidTab = -3,
    DuplicateUrl = -4
}

public class NavigationSubMenuSaveResultDto
{
    public NavigationSubMenuSaveStatus Result { get; set; }
    public int SubMenuId { get; set; }
}

/// <summary>JSON body for PATCH /api/Admin/updateNavigationTabSequenceNo: every tab id, in the new order.</summary>
public class UpdateTabSequenceDto
{
    [Required(ErrorMessage = "tabIds is required.")]
    [MinLength(1, ErrorMessage = "tabIds needs at least one tab.")]
    public List<int>? TabIds { get; set; }
}

/// <summary>JSON body for PATCH /api/Admin/updateNavigationSubMenuSequenceNo: one tab's sub menus, in the new order.</summary>
public class UpdateSubMenuSequenceDto
{
    [Required(ErrorMessage = "tabId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "tabId must be a positive number.")]
    public int? TabId { get; set; }

    [Required(ErrorMessage = "subMenuIds is required.")]
    [MinLength(1, ErrorMessage = "subMenuIds needs at least one sub menu.")]
    public List<int>? SubMenuIds { get; set; }
}

/// <summary>Outcome codes of the two sequence SPs.</summary>
public enum NavigationSequenceSaveStatus
{
    Saved = 1,
    InvalidTabOrList = -1,
    InvalidSubMenuList = -2
}

/// <summary>Query string of GET /api/Admin/getRoleWiseMenuMapping: the role's pages in a center.</summary>
public class RoleMenuMappingQueryDto
{
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [FromQuery(Name = "roleId")]
    [Required(ErrorMessage = "roleId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "roleId must be a positive number.")]
    public int? RoleId { get; set; }
}

/// <summary>JSON body for POST /api/Admin/saveUpdateRoleWiseMenuMapping: replaces the role's pages in a center.</summary>
public class SaveRoleMenuMappingDto
{
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "roleId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "roleId must be a positive number.")]
    public int? RoleId { get; set; }

    /// <summary>The role's pages after the save (empty = none).</summary>
    [Required(ErrorMessage = "subMenuIds is required (an empty list unmaps every page).")]
    public List<int>? SubMenuIds { get; set; }
}

/// <summary>Outcome codes of dbo.usp_SaveRoleWiseMenuMapping.</summary>
public enum RoleMenuMappingSaveStatus
{
    Saved = 1,
    InvalidCenter = -1,
    InvalidRole = -2,
    UnknownSubMenu = -3
}

/// <summary>Query string of GET /api/User/getUserTabAndSubMenuMapping: the logged-in user's sidebar.</summary>
public class UserNavigationQueryDto
{
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [FromQuery(Name = "roleId")]
    [Required(ErrorMessage = "roleId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "roleId must be a positive number.")]
    public int? RoleId { get; set; }
}

/// <summary>A sidebar tab.</summary>
public class UserNavigationTabDto
{
    public int TabId { get; set; }
    public string? TabName { get; set; }
    public string? IconClass { get; set; }
}

/// <summary>A sidebar page (also a Quick Link).</summary>
public class UserNavigationSubMenuDto
{
    public int SubMenuId { get; set; }
    public string? SubMenuName { get; set; }
    public string? Url { get; set; }
    public int TabId { get; set; }
}

/// <summary>Data of GET /api/User/getUserTabAndSubMenuMapping.</summary>
public class UserNavigationDto
{
    public List<UserNavigationTabDto> Tabs { get; set; } = [];
    public List<UserNavigationSubMenuDto> SubMenus { get; set; } = [];
    public List<UserNavigationSubMenuDto> FavoriteSubMenus { get; set; } = [];
}

/// <summary>JSON body for POST /api/User/saveRoleWiseUserFavoriteSubMenu: the user's Quick Links, in order.</summary>
public class SaveFavoriteSubMenuDto
{
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "roleId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "roleId must be a positive number.")]
    public int? RoleId { get; set; }

    /// <summary>The Quick Links after the save, in order (at most 5; empty = none).</summary>
    [Required(ErrorMessage = "subMenuIds is required (an empty list removes every Quick Link).")]
    [MaxLength(5, ErrorMessage = "At most 5 Quick Links can be marked.")]
    public List<int>? SubMenuIds { get; set; }
}

/// <summary>Outcome codes of dbo.usp_SaveUserFavoriteSubMenu.</summary>
public enum FavoriteSubMenuSaveStatus
{
    Saved = 1,
    TooMany = -1,
    PageNotAllowed = -2,
    RoleNotAllowed = -3
}
