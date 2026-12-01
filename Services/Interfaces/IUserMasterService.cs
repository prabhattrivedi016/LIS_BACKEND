using LisBackend.Models.DTOs.UserMaster;

namespace LisBackend.Services.Interfaces;

public interface IUserMasterService
{
    /// <summary>Gets users, optionally one by id and/or by active status.</summary>
    Task<IEnumerable<UserMasterDto>> GetUserMasterAsync(UserMasterQueryDto query);

    /// <summary>Searches users with optional filters.</summary>
    Task<IEnumerable<UserMasterDto>> SearchUserMasterAsync(SearchUserMasterQueryDto query);

    /// <summary>Activates/deactivates a user. Returns false when the user does not exist.</summary>
    Task<bool> UpdateUserStatusAsync(UserStatusUpdateDto request, string? ipAddress);

    /// <summary>
    /// Creates (userId = 0) or updates a user. Passwords are hashed here.
    /// Throws ConflictException when the userName is already used.
    /// </summary>
    Task<UserSaveResultDto> CreateUpdateUserAsync(CreateUpdateUserMasterDto request, string? ipAddress);
}
