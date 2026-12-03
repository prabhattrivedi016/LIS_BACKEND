using LisBackend.Exceptions;
using LisBackend.Models.DTOs.ProMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class ProMasterService : IProMasterService
{
    private readonly IProMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public ProMasterService(IProMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<ProMasterDto>> GetProMasterAsync(ProMasterQueryDto query) =>
        _repository.GetProMasterAsync(query);

    public async Task<ProSaveResultDto> CreateUpdateProAsync(CreateUpdateProMasterDto request)
    {
        request.ProName = request.ProName?.Trim();

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateProAsync(request, _currentUser.UserName);

        if (result.Result == ProSaveStatus.DuplicateName)
            throw new ConflictException($"PRO '{request.ProName}' already exists in this center.");

        return result;
    }
}
