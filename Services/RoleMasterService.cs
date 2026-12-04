using LisBackend.Exceptions;
using LisBackend.Models.DTOs.RoleMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class RoleMasterService : IRoleMasterService
{
    private readonly IRoleMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public RoleMasterService(IRoleMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<RoleMasterDto>> GetRoleMasterAsync(RoleMasterQueryDto query) =>
        _repository.GetRoleMasterAsync(query);

    public async Task<RoleSaveResultDto> CreateUpdateRoleAsync(CreateUpdateRoleMasterDto request)
    {
        // Trim so " Admin " and "Admin" are the same name.
        request.RoleName = request.RoleName?.Trim();
        // " 4, 1,1 " -> "1,4" (null when empty)
        request.MappingCenters = NormalizeIds(request.MappingCenters);

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateRoleAsync(request, _currentUser.UserName);

        if (result.Result == RoleSaveStatus.DuplicateName)
            throw new ConflictException($"Role name '{request.RoleName}' is already used by another role.");

        return result;
    }

    public Task<IEnumerable<FaIconMasterDto>> GetFaIconMasterAsync(FaIconMasterQueryDto query) =>
        _repository.GetFaIconMasterAsync(query);

    public async Task<IEnumerable<UserRoleDto>?> GetUserRolesAsync(int centerId)
    {
        if (_currentUser.UserId is not { } userId) return null;
        return await _repository.GetUserRolesAsync(userId, centerId);
    }

    private static string? NormalizeIds(string? ids)
    {
        var list = (ids ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .Distinct()
            .Order()
            .ToList();
        return list.Count == 0 ? null : string.Join(',', list);
    }

    public Task<IEnumerable<RoleMasterDto>> SearchRolesAsync(SearchRoleMasterQueryDto query) =>
        _repository.SearchRolesAsync(query);
}
