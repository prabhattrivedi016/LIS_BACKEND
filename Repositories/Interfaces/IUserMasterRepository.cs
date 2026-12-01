using LisBackend.Models.DTOs.UserMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IUserMasterRepository
{
    /// <summary>Runs dbo.usp_GetUserMaster. Null filters = not applied.</summary>
    Task<IEnumerable<UserMasterDto>> GetUserMasterAsync(UserMasterQueryDto query);

    /// <summary>Runs dbo.usp_SearchUserMaster. Null/blank filters = not applied.</summary>
    Task<IEnumerable<UserMasterDto>> SearchUserMasterAsync(SearchUserMasterQueryDto query);

    /// <summary>Runs dbo.usp_UpdateUserStatus. Returns false when no user has that id.</summary>
    Task<bool> UpdateUserStatusAsync(int userId, bool isActive, string? modifiedBy, string? ipAddress);

    /// <summary>
    /// Runs dbo.usp_CreateUpdateUserMaster. UserId 0 = create, otherwise update.
    /// Hashes are already hashed; null hash on update = keep the current one.
    /// </summary>
    Task<UserSaveResultDto> CreateUpdateUserAsync(
        CreateUpdateUserMasterDto request,
        string? passwordHash,
        string? profilePasswordHash,
        string? modifiedBy,
        string? ipAddress);
}
