using LisBackend.Models.DTOs.PanelMaster;

namespace LisBackend.Services.Interfaces;

public interface IPanelMasterService
{
    Task<IEnumerable<PanelMasterDto>> GetPanelMasterAsync(PanelMasterQueryDto query);

    /// <summary>
    /// Creates (panelId = 0) or updates a panel. Throws ConflictException when the panel
    /// name or code is already used by another panel of the same center.
    /// </summary>
    Task<PanelSaveResultDto> CreateUpdatePanelAsync(CreateUpdatePanelMasterDto request);
}
