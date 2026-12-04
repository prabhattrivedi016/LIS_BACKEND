using LisBackend.Models.DTOs.CenterConfiguration;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class CenterConfigurationService : ICenterConfigurationService
{
    private readonly ICenterConfigurationRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public CenterConfigurationService(ICenterConfigurationRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<CenterConfigurationDto?> GetAsync(int centerId)
    {
        var (configuration, hours) = await _repository.GetAsync(centerId);
        if (configuration is null && hours.Count == 0) return null;
        configuration ??= new CenterConfigurationDto { CenterId = centerId };
        configuration.WorkingHours = hours;
        return configuration;
    }

    public Task<int> SaveAsync(CenterConfigurationDto request) =>
        _repository.SaveAsync(request, _currentUser.UserName);

    public Task<int> SaveUserMappingAsync(SaveCenterUserMappingDto request) =>
        _repository.SaveUserMappingAsync(
            request.CenterId!.Value, (request.UserIds ?? []).Distinct(), _currentUser.UserName);
}
