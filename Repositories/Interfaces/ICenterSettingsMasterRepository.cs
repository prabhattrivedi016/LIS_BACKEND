using LisBackend.Models.DTOs.CenterSettingsMaster;

namespace LisBackend.Repositories.Interfaces;

public interface ICenterSettingsMasterRepository
{
    /// <summary>Runs dbo.usp_GetCenterSettingsMaster. Null filters mean "all".</summary>
    Task<IEnumerable<CenterSettingsMasterDto>> GetCenterSettingsAsync(CenterSettingsMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateCenterSettingsMaster: creates or updates the center's row.</summary>
    Task<CenterSettingsSaveResultDto> CreateUpdateCenterSettingsAsync(
        CreateUpdateCenterSettingsMasterDto request, string? modifiedBy);
}
