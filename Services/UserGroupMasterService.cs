using LisBackend.Exceptions;
using LisBackend.Models.DTOs.UserGroupMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class UserGroupMasterService : IUserGroupMasterService
{
    private readonly IUserGroupMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public UserGroupMasterService(IUserGroupMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<UserGroupMasterDto>> GetUserGroupMasterAsync(UserGroupMasterQueryDto query) =>
        _repository.GetUserGroupMasterAsync(query);

    public async Task<UserGroupSaveResultDto> CreateUpdateUserGroupAsync(CreateUpdateUserGroupDto request)
    {
        request.GroupName = request.GroupName?.Trim();

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateUserGroupAsync(request, _currentUser.UserName);

        if (result.Result == UserGroupSaveStatus.DuplicateName)
            throw new ConflictException($"Group '{request.GroupName}' already exists in this center.");

        return result;
    }

    public Task<UserGroupMappingResultDto> SaveUserGroupMappingAsync(SaveUserGroupMappingDto request)
    {
        // " 4, 1,1 " -> "1,4" (null when empty)
        var ids = (request.UserIds ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .Distinct()
            .Order()
            .ToList();
        request.UserIds = ids.Count == 0 ? null : string.Join(',', ids);

        return _repository.SaveUserGroupMappingAsync(request, _currentUser.UserName);
    }

    public Task<IEnumerable<UserGroupMasterDto>> SearchUserGroupsAsync(SearchUserGroupMasterQueryDto query) =>
        _repository.SearchUserGroupsAsync(query);
}
