using LisBackend.Models.DTOs.PanelMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IPanelMasterRepository
{
    /// <summary>Runs dbo.usp_GetPanelMaster. Null filters mean "all".</summary>
    Task<IEnumerable<PanelMasterDto>> GetPanelMasterAsync(PanelMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdatePanelMaster. PanelId 0 = create, otherwise update.</summary>
    Task<PanelSaveResultDto> CreateUpdatePanelAsync(CreateUpdatePanelMasterDto request, string? modifiedBy);
}
