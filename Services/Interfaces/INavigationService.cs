using LisBackend.Models.DTOs.Navigation;

namespace LisBackend.Services.Interfaces;

public interface INavigationService
{
    Task<IEnumerable<FaIconListDto>> GetFaIconListAsync(FaIconListQueryDto query);

    Task<IEnumerable<NavigationTabDto>> GetTabsAsync(NavigationTabQueryDto query);

    /// <summary>Throws ConflictException when the tab name is already used.</summary>
    Task<NavigationTabSaveResultDto> CreateUpdateTabAsync(CreateUpdateNavigationTabDto request, string? ipAddress);

    Task<IEnumerable<NavigationSubMenuDto>> GetSubMenusAsync(NavigationSubMenuQueryDto query);

    /// <summary>Throws ConflictException when the name is used in the tab or the url is used.</summary>
    Task<NavigationSubMenuSaveResultDto> CreateUpdateSubMenuAsync(
        CreateUpdateNavigationSubMenuDto request, string? ipAddress);

    Task<NavigationSequenceSaveStatus> UpdateTabSequenceAsync(UpdateTabSequenceDto request);
    Task<NavigationSequenceSaveStatus> UpdateSubMenuSequenceAsync(UpdateSubMenuSequenceDto request);

    Task<IEnumerable<int>> GetRoleMenuMappingAsync(RoleMenuMappingQueryDto query);
    Task<RoleMenuMappingSaveStatus> SaveRoleMenuMappingAsync(SaveRoleMenuMappingDto request);

    /// <summary>The logged-in user's sidebar; null when the token has no user.</summary>
    Task<UserNavigationDto?> GetUserNavigationAsync(UserNavigationQueryDto query);

    /// <summary>The logged-in user's Quick Links; null when the token has no user.</summary>
    Task<FavoriteSubMenuSaveStatus?> SaveFavoriteSubMenusAsync(SaveFavoriteSubMenuDto request);
}
