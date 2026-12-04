using LisBackend.Models.DTOs.UserAuthorization;

namespace LisBackend.Repositories.Interfaces;

/// <summary>User Authorization: Roles, Page Access and User Rights of a user / user group in a center.</summary>
public interface IUserAuthorizationRepository
{
    Task<IEnumerable<UserRightDto>> GetUserRightsAsync(UserRightMasterQueryDto query);

    /// <summary>Runs dbo.usp_GetUserAuthorization: the granted ids of one section.</summary>
    Task<IEnumerable<int>> GetGrantsAsync(UserAuthorizationKeyDto key);

    /// <summary>Runs dbo.usp_SaveUserAuthorization: replaces the granted ids of one section.</summary>
    Task<UserAuthorizationSaveStatus> SaveGrantsAsync(SaveUserAuthorizationDto request, string? modifiedBy);
}
