using LisBackend.Models.DTOs.CenterSettingsMaster;

namespace LisBackend.Services.Interfaces;

public interface ICenterSettingsMasterService
{
    Task<IEnumerable<CenterSettingsMasterDto>> GetCenterSettingsAsync(CenterSettingsMasterQueryDto query);

    /// <summary>Creates the center's settings the first time, updates them after that.</summary>
    Task<CenterSettingsSaveResultDto> CreateUpdateCenterSettingsAsync(CreateUpdateCenterSettingsMasterDto request);
}
