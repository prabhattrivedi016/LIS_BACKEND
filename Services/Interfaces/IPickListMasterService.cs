using LisBackend.Models.DTOs.PickListMaster;

namespace LisBackend.Services.Interfaces;

public interface IPickListMasterService
{
    Task<IEnumerable<PickListMasterDto>> GetPickListMasterAsync(PickListMasterQueryDto query);
}
