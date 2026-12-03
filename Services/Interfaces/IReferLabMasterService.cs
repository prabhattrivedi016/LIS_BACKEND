using LisBackend.Models.DTOs.ReferLabMaster;

namespace LisBackend.Services.Interfaces;

public interface IReferLabMasterService
{
    Task<IEnumerable<ReferLabMasterDto>> GetReferLabMasterAsync(ReferLabMasterQueryDto query);

    /// <summary>
    /// Creates (referLabId = 0) or updates a refer lab. Throws ConflictException when the name is
    /// already used by another refer lab of the same center.
    /// </summary>
    Task<ReferLabSaveResultDto> CreateUpdateReferLabAsync(CreateUpdateReferLabMasterDto request);
}
