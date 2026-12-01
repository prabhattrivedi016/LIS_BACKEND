using LisBackend.Models.DTOs.CenterMaster;
using LisBackend.Models.Entities;

namespace LisBackend.Services.Interfaces;

public interface ICenterMasterService
{
    Task<IEnumerable<CenterDetailsDto>> GetCenterDetailsAsync(CenterDetailsQueryDto query);
    Task<IEnumerable<CenterDetailsDto>> SearchCenterMasterAsync(SearchCenterMasterQueryDto query);
    Task<bool> UpdateCenterStatusAsync(CenterStatusUpdateDto request);

    /// <summary>Creates (centerId = 0) or updates a center. Throws ConflictException on duplicate code.</summary>
    Task<CenterSaveResultDto> CreateUpdateCenterAsync(CreateUpdateCenterMasterDto request);

    Task<IEnumerable<CenterMaster>> GetAllAsync();
    Task<CenterMaster?> GetByIdAsync(int centerId);
    Task<CenterMaster> CreateAsync(CenterMasterRequestDto request);
    Task<CenterMaster?> UpdateAsync(int centerId, CenterMasterRequestDto request);
    Task<bool> DeleteAsync(int centerId);
}
