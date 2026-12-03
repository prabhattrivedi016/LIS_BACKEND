using LisBackend.Models.DTOs.ReferLabMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IReferLabMasterRepository
{
    /// <summary>Runs dbo.usp_GetReferLabMaster. Null filters mean "all".</summary>
    Task<IEnumerable<ReferLabMasterDto>> GetReferLabMasterAsync(ReferLabMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateReferLabMaster. ReferLabId 0 = create, otherwise update.</summary>
    Task<ReferLabSaveResultDto> CreateUpdateReferLabAsync(CreateUpdateReferLabMasterDto request, string? modifiedBy);
}
