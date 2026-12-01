using LisBackend.Exceptions;
using LisBackend.Models.DTOs.CenterMaster;
using LisBackend.Models.Entities;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class CenterMasterService : ICenterMasterService
{
    private readonly ICenterMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public CenterMasterService(ICenterMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<CenterDetailsDto>> GetCenterDetailsAsync(CenterDetailsQueryDto query) =>
        _repository.GetCenterDetailsAsync(query);

    public Task<IEnumerable<CenterDetailsDto>> SearchCenterMasterAsync(SearchCenterMasterQueryDto query) =>
        _repository.SearchCenterMasterAsync(query);

    // Values are guaranteed present and valid by the DTO's [Required]/[Range] checks.
    // lastModifiedBy = the logged-in user from the access token.
    public Task<bool> UpdateCenterStatusAsync(CenterStatusUpdateDto request) =>
        _repository.UpdateCenterStatusAsync(request.CenterId!.Value, request.IsActive == 1, _currentUser.UserName);

    public async Task<CenterSaveResultDto> CreateUpdateCenterAsync(CreateUpdateCenterMasterDto request)
    {
        // Trim text so " GWT001 " and "GWT001" are treated as the same code.
        request.CenterName = request.CenterName?.Trim();
        request.CenterCode = request.CenterCode?.Trim();

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateCenterAsync(request, _currentUser.UserName);

        if (result.Result == CenterSaveStatus.DuplicateCode)
            throw new ConflictException($"Center code '{request.CenterCode}' is already used by another center.");

        return result;
    }

    public Task<IEnumerable<CenterMaster>> GetAllAsync() => _repository.GetAllAsync();

    public Task<CenterMaster?> GetByIdAsync(int centerId) => _repository.GetByIdAsync(centerId);

    public async Task<CenterMaster> CreateAsync(CenterMasterRequestDto request)
    {
        if (await _repository.CodeExistsAsync(request.CenterCode))
            throw new ConflictException($"Center code '{request.CenterCode}' already exists.");

        var center = Map(request);
        center.CenterId = await _repository.CreateAsync(center);
        return center;
    }

    public async Task<CenterMaster?> UpdateAsync(int centerId, CenterMasterRequestDto request)
    {
        if (await _repository.GetByIdAsync(centerId) is null)
            return null;

        if (await _repository.CodeExistsAsync(request.CenterCode, centerId))
            throw new ConflictException($"Center code '{request.CenterCode}' already exists.");

        var center = Map(request);
        center.CenterId = centerId;
        await _repository.UpdateAsync(center);
        return center;
    }

    public Task<bool> DeleteAsync(int centerId) => _repository.DeleteAsync(centerId);

    private static CenterMaster Map(CenterMasterRequestDto r) => new()
    {
        CenterName = r.CenterName,
        CenterCode = r.CenterCode,
        Email = r.Email,
        Contact = r.Contact,
        CenterType = r.CenterType,
        ActiveInBranches = r.ActiveInBranches,
        Address = r.Address,
        Pincode = r.Pincode,
        IsActive = r.IsActive
    };
}
