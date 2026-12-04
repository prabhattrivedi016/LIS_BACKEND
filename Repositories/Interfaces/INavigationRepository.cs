using LisBackend.Models.DTOs.Navigation;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Navigation Pane (tabs, sub menus, ordering, Page Mapping) and the user's sidebar.</summary>
public interface INavigationRepository
{
    Task<IEnumerable<FaIconListDto>> GetFaIconListAsync(FaIconListQueryDto query);

    Task<IEnumerable<NavigationTabDto>> GetTabsAsync(NavigationTabQueryDto query);
    Task<NavigationTabSaveResultDto> CreateUpdateTabAsync(
        CreateUpdateNavigationTabDto request, string? modifiedBy, string? ipAddress);

    Task<IEnumerable<NavigationSubMenuDto>> GetSubMenusAsync(NavigationSubMenuQueryDto query);
    Task<NavigationSubMenuSaveResultDto> CreateUpdateSubMenuAsync(
        CreateUpdateNavigationSubMenuDto request, string? modifiedBy, string? ipAddress);

    Task<NavigationSequenceSaveStatus> UpdateTabSequenceAsync(IEnumerable<int> tabIds, string? modifiedBy);
    Task<NavigationSequenceSaveStatus> UpdateSubMenuSequenceAsync(
        int tabId, IEnumerable<int> subMenuIds, string? modifiedBy);

    Task<IEnumerable<int>> GetRoleMenuMappingAsync(int centerId, int roleId);
    Task<RoleMenuMappingSaveStatus> SaveRoleMenuMappingAsync(
        int centerId, int roleId, IEnumerable<int> subMenuIds, string? modifiedBy);

    Task<UserNavigationDto> GetUserNavigationAsync(int userId, int centerId, int roleId);
    Task<FavoriteSubMenuSaveStatus> SaveFavoriteSubMenusAsync(
        int userId, int centerId, int roleId, IEnumerable<int> subMenuIds);
}
