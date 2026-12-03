using LisBackend.Exceptions;
using LisBackend.Models.DTOs.CollectionAreaMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class CollectionAreaMasterService : ICollectionAreaMasterService
{
    private readonly ICollectionAreaMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public CollectionAreaMasterService(ICollectionAreaMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<CollectionAreaDto>> GetAreasAsync(CollectionAreaQueryDto query) =>
        _repository.GetAreasAsync(query);

    public async Task<CollectionAreaSaveResultDto> CreateUpdateAreaAsync(CreateUpdateCollectionAreaDto request)
    {
        request.Pincode = request.Pincode?.Trim();
        request.AreaName = request.AreaName?.Trim();

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateAreaAsync(request, _currentUser.UserName);

        if (result.Result == CollectionAreaSaveStatus.DuplicateArea)
            throw new ConflictException($"Area '{request.AreaName}' ({request.Pincode}) already exists in this center.");

        return result;
    }

    public Task<IEnumerable<CollectionSlotDto>> GetSlotsAsync(CollectionSlotQueryDto query) =>
        _repository.GetSlotsAsync(query);

    public async Task<CollectionSlotSaveResultDto> CreateUpdateSlotAsync(CreateUpdateCollectionSlotDto request)
    {
        var result = await _repository.CreateUpdateSlotAsync(request, _currentUser.UserName);

        if (result.Result == CollectionSlotSaveStatus.DuplicateTimes)
            throw new ConflictException($"The slot {request.StartTime}–{request.EndTime} already exists in this center.");

        return result;
    }
}
