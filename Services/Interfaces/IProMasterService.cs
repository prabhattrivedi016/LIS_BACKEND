using LisBackend.Models.DTOs.ProMaster;

namespace LisBackend.Services.Interfaces;

public interface IProMasterService
{
    Task<IEnumerable<ProMasterDto>> GetProMasterAsync(ProMasterQueryDto query);

    /// <summary>
    /// Creates (proId = 0) or updates a PRO. Throws ConflictException when the name is
    /// already used by another PRO of the same center.
    /// </summary>
    Task<ProSaveResultDto> CreateUpdateProAsync(CreateUpdateProMasterDto request);
}
