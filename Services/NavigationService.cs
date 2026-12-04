using LisBackend.Exceptions;
using LisBackend.Models.DTOs.Navigation;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class NavigationService : INavigationService
{
    private readonly INavigationRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public NavigationService(INavigationRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<FaIconListDto>> GetFaIconListAsync(FaIconListQueryDto query) =>
        _repository.GetFaIconListAsync(query);

    public Task<IEnumerable<NavigationTabDto>> GetTabsAsync(NavigationTabQueryDto query) =>
        _repository.GetTabsAsync(query);

    public async Task<NavigationTabSaveResultDto> CreateUpdateTabAsync(
        CreateUpdateNavigationTabDto request, string? ipAddress)
    {
        request.TabName = request.TabName?.Trim();
        var result = await _repository.CreateUpdateTabAsync(request, _currentUser.UserName, ipAddress);

        if (result.Result == NavigationTabSaveStatus.DuplicateName)
            throw new ConflictException($"Tab '{request.TabName}' already exists.");

        return result;
    }

    public Task<IEnumerable<NavigationSubMenuDto>> GetSubMenusAsync(NavigationSubMenuQueryDto query) =>
        _repository.GetSubMenusAsync(query);

    public async Task<NavigationSubMenuSaveResultDto> CreateUpdateSubMenuAsync(
        CreateUpdateNavigationSubMenuDto request, string? ipAddress)
    {
        request.SubMenuName = request.SubMenuName?.Trim();
        request.Url = request.Url?.Trim();
        var result = await _repository.CreateUpdateSubMenuAsync(request, _currentUser.UserName, ipAddress);

        if (result.Result == NavigationSubMenuSaveStatus.DuplicateName)
            throw new ConflictException($"'{request.SubMenuName}' already exists in this tab.");
        if (result.Result == NavigationSubMenuSaveStatus.DuplicateUrl)
            throw new ConflictException($"Url '{request.Url}' is already in use.");

        return result;
    }

    public Task<NavigationSequenceSaveStatus> UpdateTabSequenceAsync(UpdateTabSequenceDto request) =>
        _repository.UpdateTabSequenceAsync(request.TabIds ?? [], _currentUser.UserName);

    public Task<NavigationSequenceSaveStatus> UpdateSubMenuSequenceAsync(UpdateSubMenuSequenceDto request) =>
        _repository.UpdateSubMenuSequenceAsync(request.TabId!.Value, request.SubMenuIds ?? [], _currentUser.UserName);

    public Task<IEnumerable<int>> GetRoleMenuMappingAsync(RoleMenuMappingQueryDto query) =>
        _repository.GetRoleMenuMappingAsync(query.CenterId!.Value, query.RoleId!.Value);

    public Task<RoleMenuMappingSaveStatus> SaveRoleMenuMappingAsync(SaveRoleMenuMappingDto request) =>
        _repository.SaveRoleMenuMappingAsync(
            request.CenterId!.Value, request.RoleId!.Value, (request.SubMenuIds ?? []).Distinct(), _currentUser.UserName);

    public async Task<UserNavigationDto?> GetUserNavigationAsync(UserNavigationQueryDto query)
    {
        if (_currentUser.UserId is not int userId) return null;
        return await _repository.GetUserNavigationAsync(userId, query.CenterId!.Value, query.RoleId!.Value);
    }

    public async Task<FavoriteSubMenuSaveStatus?> SaveFavoriteSubMenusAsync(SaveFavoriteSubMenuDto request)
    {
        if (_currentUser.UserId is not int userId) return null;
        return await _repository.SaveFavoriteSubMenusAsync(
            userId, request.CenterId!.Value, request.RoleId!.Value, (request.SubMenuIds ?? []).Distinct());
    }
}
