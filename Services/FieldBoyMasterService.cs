using LisBackend.Exceptions;
using LisBackend.Models.DTOs.FieldBoyMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class FieldBoyMasterService : IFieldBoyMasterService
{
    private readonly IFieldBoyMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public FieldBoyMasterService(IFieldBoyMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<FieldBoyMasterDto>> GetFieldBoyMasterAsync(FieldBoyMasterQueryDto query) =>
        _repository.GetFieldBoyMasterAsync(query);

    public async Task<FieldBoySaveResultDto> CreateUpdateFieldBoyAsync(
        CreateUpdateFieldBoyMasterDto request, string? ipAddress)
    {
        // Trim so " FB001 " and "FB001" are the same code.
        request.FieldBoyCode = request.FieldBoyCode?.Trim();
        request.FullName = request.FullName?.Trim();
        request.Mobile = request.Mobile?.Trim();
        request.Email = request.Email?.Trim().ToLowerInvariant() ?? "";
        request.VehicleNumber = request.VehicleNumber?.Trim().ToUpperInvariant() ?? "";
        request.IdProof = string.IsNullOrWhiteSpace(request.IdProof) ? null : request.IdProof.Trim();
        // " 400602, 400601,400601 " -> "400601,400602" (null when empty)
        var pincodes = (request.ServicePincodes ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .Order()
            .ToList();
        request.ServicePincodes = pincodes.Count == 0 ? null : string.Join(',', pincodes);

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateFieldBoyAsync(request, _currentUser.UserName, ipAddress);

        if (result.Result == FieldBoySaveStatus.DuplicateCode)
            throw new ConflictException($"Code '{request.FieldBoyCode}' is already used by another field boy of this center.");

        return result;
    }

    public Task<IEnumerable<FieldBoyShiftDto>> GetShiftsAsync(FieldBoyShiftQueryDto query) =>
        _repository.GetShiftsAsync(query);

    public async Task<FieldBoyShiftSaveResultDto> CreateUpdateShiftAsync(CreateUpdateFieldBoyShiftDto request)
    {
        var result = await _repository.CreateUpdateShiftAsync(request, _currentUser.UserName);

        if (result.Result == FieldBoyShiftSaveStatus.DuplicateTimes)
            throw new ConflictException($"The shift {request.StartTime}–{request.EndTime} already exists.");

        return result;
    }
}
