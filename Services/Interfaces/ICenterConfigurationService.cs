using LisBackend.Models.DTOs.CenterConfiguration;

namespace LisBackend.Services.Interfaces;

public interface ICenterConfigurationService
{
    /// <summary>The center's configuration and working hours; null when nothing is saved for it.</summary>
    Task<CenterConfigurationDto?> GetAsync(int centerId);

    /// <summary>1 created, 2 updated, -1 unknown center, -2 bad working hours.</summary>
    Task<int> SaveAsync(CenterConfigurationDto request);

    /// <summary>1 saved, -1 unknown center, -2 unknown user.</summary>
    Task<int> SaveUserMappingAsync(SaveCenterUserMappingDto request);
}
