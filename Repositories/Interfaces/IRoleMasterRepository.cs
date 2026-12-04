using LisBackend.Models.DTOs.RoleMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IRoleMasterRepository
{
    /// <summary>Runs dbo.usp_GetRoleMaster. Null filters mean "all".</summary>
    Task<IEnumerable<RoleMasterDto>> GetRoleMasterAsync(RoleMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateRoleMaster. RoleId 0 = create, otherwise update.</summary>
    Task<RoleSaveResultDto> CreateUpdateRoleAsync(CreateUpdateRoleMasterDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_GetFaIconMaster (the role icons).</summary>
    Task<IEnumerable<FaIconMasterDto>> GetFaIconMasterAsync(FaIconMasterQueryDto query);

    /// <summary>Runs dbo.usp_GetUserRoles: the branch's active roles with the user's favourites.</summary>
    Task<IEnumerable<UserRoleDto>> GetUserRolesAsync(int userId, int centerId);

    /// <summary>Runs dbo.usp_SearchRoleMaster. Null filters mean "not applied".</summary>
    Task<IEnumerable<RoleMasterDto>> SearchRolesAsync(SearchRoleMasterQueryDto query);
}
