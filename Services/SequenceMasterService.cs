using LisBackend.Exceptions;
using LisBackend.Models.DTOs.SequenceMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class SequenceMasterService : ISequenceMasterService
{
    private readonly ISequenceMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public SequenceMasterService(ISequenceMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<SequenceMasterDto>> GetSequenceMasterAsync(SequenceMasterQueryDto query) =>
        _repository.GetSequenceMasterAsync(query);

    public async Task<SequenceSaveResultDto> CreateUpdateSequenceAsync(CreateUpdateSequenceMasterDto request, string? ipAddress)
    {
        // Trim so " UHID " and "UHID" are treated as the same name.
        request.Name = request.Name?.Trim();
        request.Prefix = request.Prefix?.Trim();
        request.Preview = request.Preview?.Trim();

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateSequenceAsync(request, _currentUser.UserName, ipAddress);

        if (result.Result == SequenceSaveStatus.DuplicateName)
            throw new ConflictException(
                $"Sequence name '{request.Name}' is already used by another sequence of center {request.CenterId}.");

        return result;
    }
}
