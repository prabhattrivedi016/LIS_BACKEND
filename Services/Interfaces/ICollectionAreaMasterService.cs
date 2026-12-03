using LisBackend.Models.DTOs.CollectionAreaMaster;

namespace LisBackend.Services.Interfaces;

public interface ICollectionAreaMasterService
{
    Task<IEnumerable<CollectionAreaDto>> GetAreasAsync(CollectionAreaQueryDto query);

    /// <summary>
    /// Creates (areaId = 0) or updates an area. Throws ConflictException when the center already has
    /// the same pincode + area name.
    /// </summary>
    Task<CollectionAreaSaveResultDto> CreateUpdateAreaAsync(CreateUpdateCollectionAreaDto request);

    Task<IEnumerable<CollectionSlotDto>> GetSlotsAsync(CollectionSlotQueryDto query);

    /// <summary>Creates (slotId = 0) or updates a slot. Throws ConflictException for a duplicate slot of the center.</summary>
    Task<CollectionSlotSaveResultDto> CreateUpdateSlotAsync(CreateUpdateCollectionSlotDto request);
}
