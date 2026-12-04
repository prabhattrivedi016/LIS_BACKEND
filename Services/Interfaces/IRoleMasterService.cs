using LisBackend.Models.DTOs.RoleMaster;

namespace LisBackend.Services.Interfaces;

public interface IRoleMasterService
{
    Task<IEnumerable<RoleMasterDto>> GetRoleMasterAsync(RoleMasterQueryDto query);

    /// <summary>
    /// Creates (roleId = 0) or updates a role. Throws ConflictException when the role name
    /// is already used by another role.
    /// </summary>
    Task<RoleSaveResultDto> CreateUpdateRoleAsync(CreateUpdateRoleMasterDto request);

    Task<IEnumerable<FaIconMasterDto>> GetFaIconMasterAsync(FaIconMasterQueryDto query);

    /// <summary>The logged-in user's roles in a branch (null when the token has no user).</summary>
    Task<IEnumerable<UserRoleDto>?> GetUserRolesAsync(int centerId);

    /// <summary>Search (HTTP QUERY); every filter is optional.</summary>
    Task<IEnumerable<RoleMasterDto>> SearchRolesAsync(SearchRoleMasterQueryDto query);
}
