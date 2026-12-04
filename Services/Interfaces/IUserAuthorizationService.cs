using LisBackend.Models.DTOs.UserAuthorization;

namespace LisBackend.Services.Interfaces;

public interface IUserAuthorizationService
{
    Task<IEnumerable<UserRightDto>> GetUserRightsAsync(UserRightMasterQueryDto query);
    Task<IEnumerable<int>> GetGrantsAsync(UserAuthorizationKeyDto key);
    Task<UserAuthorizationSaveStatus> SaveGrantsAsync(SaveUserAuthorizationDto request);
}
