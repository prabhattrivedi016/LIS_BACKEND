using LisBackend.Models.DTOs.UserGroupMaster;

namespace LisBackend.Services.Interfaces;

public interface IUserGroupMasterService
{
    Task<IEnumerable<UserGroupMasterDto>> GetUserGroupMasterAsync(UserGroupMasterQueryDto query);

    /// <summary>
    /// Creates (groupId = 0) or updates a group. Throws ConflictException when the name is
    /// already used by another group of the same center.
    /// </summary>
    Task<UserGroupSaveResultDto> CreateUpdateUserGroupAsync(CreateUpdateUserGroupDto request);

    /// <summary>Replaces the group's mapped users.</summary>
    Task<UserGroupMappingResultDto> SaveUserGroupMappingAsync(SaveUserGroupMappingDto request);

    /// <summary>Search (HTTP QUERY); every filter is optional.</summary>
    Task<IEnumerable<UserGroupMasterDto>> SearchUserGroupsAsync(SearchUserGroupMasterQueryDto query);
}
