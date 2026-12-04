using LisBackend.Exceptions;
using LisBackend.Models.DTOs.DepartmentMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class DepartmentMasterService : IDepartmentMasterService
{
    private readonly IDepartmentMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public DepartmentMasterService(IDepartmentMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<DepartmentMasterDto>> GetDepartmentsAsync(DepartmentMasterQueryDto query) =>
        _repository.GetDepartmentsAsync(query);

    public async Task<DepartmentSaveResultDto> CreateUpdateDepartmentAsync(CreateUpdateDepartmentMasterDto request)
    {
        request.DepartmentName = request.DepartmentName?.Trim();
        // codes are kept in upper case ("hem" and "HEM" are the same code)
        request.DepartmentCode = request.DepartmentCode?.Trim().ToUpperInvariant();
        request.ReportFooterNote = string.IsNullOrWhiteSpace(request.ReportFooterNote)
            ? null
            : request.ReportFooterNote.Trim();

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateDepartmentAsync(request, _currentUser.UserName);

        if (result.Result == DepartmentSaveStatus.DuplicateName)
            throw new ConflictException($"Department '{request.DepartmentName}' already exists.");
        if (result.Result == DepartmentSaveStatus.DuplicateCode)
            throw new ConflictException($"Code '{request.DepartmentCode}' is already used by another department.");

        return result;
    }

    public Task<IEnumerable<DepartmentOptionDto>> GetOptionsAsync(DepartmentOptionQueryDto query) =>
        _repository.GetOptionsAsync(query);

    public async Task<DepartmentOptionSaveResultDto> CreateUpdateOptionAsync(CreateUpdateDepartmentOptionDto request)
    {
        request.OptionName = request.OptionName?.Trim();

        var result = await _repository.CreateUpdateOptionAsync(request, _currentUser.UserName);

        if (result.Result == DepartmentOptionSaveStatus.DuplicateName)
            throw new ConflictException($"'{request.OptionName}' already exists.");

        return result;
    }

    public Task<IEnumerable<DepartmentMasterDto>> SearchDepartmentsAsync(SearchDepartmentMasterQueryDto query) =>
        _repository.SearchDepartmentsAsync(query);
}
