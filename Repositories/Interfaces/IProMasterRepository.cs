using LisBackend.Models.DTOs.ProMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IProMasterRepository
{
    /// <summary>Runs dbo.usp_GetProMaster. Null filters mean "all".</summary>
    Task<IEnumerable<ProMasterDto>> GetProMasterAsync(ProMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateProMaster. ProId 0 = create, otherwise update.</summary>
    Task<ProSaveResultDto> CreateUpdateProAsync(CreateUpdateProMasterDto request, string? modifiedBy);
}
