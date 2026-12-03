using LisBackend.Exceptions;
using LisBackend.Models.DTOs.ReferLabMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class ReferLabMasterService : IReferLabMasterService
{
    private readonly IReferLabMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public ReferLabMasterService(IReferLabMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<ReferLabMasterDto>> GetReferLabMasterAsync(ReferLabMasterQueryDto query) =>
        _repository.GetReferLabMasterAsync(query);

    public async Task<ReferLabSaveResultDto> CreateUpdateReferLabAsync(CreateUpdateReferLabMasterDto request)
    {
        request.ReferLabName = request.ReferLabName?.Trim();
        request.ContactPerson = BlankToNull(request.ContactPerson);
        request.ContactNumber = BlankToNull(request.ContactNumber);
        request.Address = BlankToNull(request.Address);

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateReferLabAsync(request, _currentUser.UserName);

        if (result.Result == ReferLabSaveStatus.DuplicateName)
            throw new ConflictException($"Refer lab '{request.ReferLabName}' already exists in this center.");

        return result;
    }

    private static string? BlankToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
