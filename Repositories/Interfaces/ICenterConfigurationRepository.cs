using LisBackend.Models.DTOs.CenterConfiguration;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Center Configuration: the extra per-center settings, working hours and user mapping.</summary>
public interface ICenterConfigurationRepository
{
    /// <summary>Runs dbo.usp_GetCenterConfiguration; null when nothing is saved (working hours may still exist).</summary>
    Task<(CenterConfigurationDto? Configuration, List<WorkingHourDto> WorkingHours)> GetAsync(int centerId);

    /// <summary>Runs dbo.usp_SaveCenterConfiguration: 1 created, 2 updated, -1 unknown center, -2 bad working hours.</summary>
    Task<int> SaveAsync(CenterConfigurationDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_SaveCenterUserMapping: 1 saved, -1 unknown center, -2 unknown user.</summary>
    Task<int> SaveUserMappingAsync(int centerId, IEnumerable<int> userIds, string? modifiedBy);
}
