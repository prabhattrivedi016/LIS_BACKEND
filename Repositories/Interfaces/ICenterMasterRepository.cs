using LisBackend.Models.DTOs.CenterMaster;
using LisBackend.Models.Entities;

namespace LisBackend.Repositories.Interfaces;

public interface ICenterMasterRepository
{
    /// <summary>Runs dbo.usp_GetCenterDetails. Null filters mean "all".</summary>
    Task<IEnumerable<CenterDetailsDto>> GetCenterDetailsAsync(CenterDetailsQueryDto query);

    /// <summary>Runs dbo.usp_SearchCenterMaster. Null filters are not applied.</summary>
    Task<IEnumerable<CenterDetailsDto>> SearchCenterMasterAsync(SearchCenterMasterQueryDto query);

    /// <summary>Runs dbo.usp_UpdateCenterStatus. Returns false if the center does not exist.</summary>
    Task<bool> UpdateCenterStatusAsync(int centerId, bool isActive, string? modifiedBy);

    /// <summary>Runs dbo.usp_CreateUpdateCenterMaster. CenterId 0 = create, otherwise update.</summary>
    Task<CenterSaveResultDto> CreateUpdateCenterAsync(CreateUpdateCenterMasterDto request, string? modifiedBy);

    Task<IEnumerable<CenterMaster>> GetAllAsync();
    Task<CenterMaster?> GetByIdAsync(int centerId);
    Task<bool> CodeExistsAsync(string centerCode, int? excludeCenterId = null);
    Task<int> CreateAsync(CenterMaster center);
    Task<bool> UpdateAsync(CenterMaster center);
    Task<bool> DeleteAsync(int centerId);
}
