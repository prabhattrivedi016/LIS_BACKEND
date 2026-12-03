using LisBackend.Exceptions;
using LisBackend.Models.DTOs.RateListMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class RateListMasterService : IRateListMasterService
{
    private readonly IRateListMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public RateListMasterService(IRateListMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<RateListMasterDto>> GetRateListMasterAsync(RateListMasterQueryDto query) =>
        _repository.GetRateListMasterAsync(query);

    public async Task<IEnumerable<RateListDropdownDto>?> GetActiveBranchRateListsAsync()
    {
        // The branch always comes from the token, never from the client.
        if (_currentUser.CenterId is not int centerId)
            return null;

        return await _repository.GetRateListDropdownAsync(centerId);
    }

    public async Task<RateListSaveResultDto> CreateUpdateRateListAsync(CreateUpdateRateListMasterDto request)
    {
        // Trim so " CASH " and "CASH" are treated as the same name.
        request.RateListName = request.RateListName?.Trim();

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateRateListAsync(request, _currentUser.UserName);

        if (result.Result == RateListSaveStatus.DuplicateName)
            throw new ConflictException(
                $"Rate list name '{request.RateListName}' is already used by another rate list of center {request.CenterId}.");

        return result;
    }
}
