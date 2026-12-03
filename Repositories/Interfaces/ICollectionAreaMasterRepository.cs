using LisBackend.Models.DTOs.CollectionAreaMaster;

namespace LisBackend.Repositories.Interfaces;

public interface ICollectionAreaMasterRepository
{
    /// <summary>Runs dbo.usp_GetCollectionAreaMaster. Null filters mean "all".</summary>
    Task<IEnumerable<CollectionAreaDto>> GetAreasAsync(CollectionAreaQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateCollectionAreaMaster. AreaId 0 = create, otherwise update.</summary>
    Task<CollectionAreaSaveResultDto> CreateUpdateAreaAsync(CreateUpdateCollectionAreaDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_GetCollectionSlotMaster. Null filters mean "all".</summary>
    Task<IEnumerable<CollectionSlotDto>> GetSlotsAsync(CollectionSlotQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateCollectionSlotMaster. SlotId 0 = create, otherwise update.</summary>
    Task<CollectionSlotSaveResultDto> CreateUpdateSlotAsync(CreateUpdateCollectionSlotDto request, string? modifiedBy);
}
