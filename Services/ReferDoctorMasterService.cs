using LisBackend.Exceptions;
using LisBackend.Models.DTOs.ReferDoctorMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class ReferDoctorMasterService : IReferDoctorMasterService
{
    private readonly IReferDoctorMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public ReferDoctorMasterService(IReferDoctorMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<ReferDoctorMasterDto>> GetReferDoctorMasterAsync(ReferDoctorMasterQueryDto query) =>
        _repository.GetReferDoctorMasterAsync(query);

    public async Task<ReferDoctorSaveResultDto> CreateUpdateReferDoctorAsync(CreateUpdateReferDoctorMasterDto request)
    {
        request.DoctorName = request.DoctorName?.Trim();
        request.Contact = BlankToNull(request.Contact);
        request.ClinicName = BlankToNull(request.ClinicName);
        request.Address = BlankToNull(request.Address);

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateReferDoctorAsync(request, _currentUser.UserName);

        if (result.Result == ReferDoctorSaveStatus.DuplicateNameContact)
            throw new ConflictException(request.Contact is null
                ? $"Refer doctor '{request.DoctorName}' without a contact already exists in this center."
                : $"Refer doctor '{request.DoctorName}' with contact {request.Contact} already exists in this center.");

        return result;
    }

    private static string? BlankToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public Task<IEnumerable<ReferDoctorMasterDto>> SearchReferDoctorsAsync(SearchReferDoctorMasterQueryDto query) =>
        _repository.SearchReferDoctorsAsync(query);
}
