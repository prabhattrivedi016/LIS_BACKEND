using LisBackend.Models.DTOs.UserAuthorization;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class UserAuthorizationService : IUserAuthorizationService
{
    private readonly IUserAuthorizationRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public UserAuthorizationService(IUserAuthorizationRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<UserRightDto>> GetUserRightsAsync(UserRightMasterQueryDto query) =>
        _repository.GetUserRightsAsync(query);

    public Task<IEnumerable<int>> GetGrantsAsync(UserAuthorizationKeyDto key)
    {
        // roles are granted for every role (0); a missing roleId means "every role"
        key.RoleId = key.Section == "roles" ? 0 : key.RoleId ?? 0;
        return _repository.GetGrantsAsync(key);
    }

    public Task<UserAuthorizationSaveStatus> SaveGrantsAsync(SaveUserAuthorizationDto request)
    {
        request.RoleId = request.Section == "roles" ? 0 : request.RoleId ?? 0;
        request.ItemIds = request.ItemIds?.Distinct().ToList();
        return _repository.SaveGrantsAsync(request, _currentUser.UserName);
    }
}
