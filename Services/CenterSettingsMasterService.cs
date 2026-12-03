using LisBackend.Models.DTOs.CenterSettingsMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class CenterSettingsMasterService : ICenterSettingsMasterService
{
    private readonly ICenterSettingsMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public CenterSettingsMasterService(ICenterSettingsMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<CenterSettingsMasterDto>> GetCenterSettingsAsync(CenterSettingsMasterQueryDto query) =>
        _repository.GetCenterSettingsAsync(query);

    public Task<CenterSettingsSaveResultDto> CreateUpdateCenterSettingsAsync(CreateUpdateCenterSettingsMasterDto request)
    {
        request.OwnerName = request.OwnerName?.Trim();
        // PAN in upper case; empty = none (and then it cannot be verified)
        request.PanNo = string.IsNullOrWhiteSpace(request.PanNo) ? null : request.PanNo.Trim().ToUpperInvariant();
        if (request.PanNo is null) request.IsPanVerified = 0;
        request.DealDocumentName = request.DealDocumentName?.Trim();

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        return _repository.CreateUpdateCenterSettingsAsync(request, _currentUser.UserName);
    }
}
