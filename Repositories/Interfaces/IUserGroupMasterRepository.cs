using LisBackend.Models.DTOs.UserGroupMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IUserGroupMasterRepository
{
    /// <summary>Runs dbo.usp_GetUserGroupMaster. Null filters mean "all".</summary>
    Task<IEnumerable<UserGroupMasterDto>> GetUserGroupMasterAsync(UserGroupMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateUserGroupMaster. GroupId 0 = create, otherwise update.</summary>
    Task<UserGroupSaveResultDto> CreateUpdateUserGroupAsync(CreateUpdateUserGroupDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_SaveUserGroupMapping: replaces the group's users.</summary>
    Task<UserGroupMappingResultDto> SaveUserGroupMappingAsync(SaveUserGroupMappingDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_SearchUserGroupMaster. Null filters mean "not applied".</summary>
    Task<IEnumerable<UserGroupMasterDto>> SearchUserGroupsAsync(SearchUserGroupMasterQueryDto query);
}
