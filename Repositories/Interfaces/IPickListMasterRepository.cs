using LisBackend.Models.DTOs.PickListMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IPickListMasterRepository
{
    /// <summary>Runs dbo.usp_GetPickListMaster for one pick list name.</summary>
    Task<IEnumerable<PickListMasterDto>> GetPickListMasterAsync(string name);
}
