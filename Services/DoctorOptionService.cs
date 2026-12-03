using LisBackend.Exceptions;
using LisBackend.Models.DTOs.DoctorMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class DoctorOptionService : IDoctorOptionService
{
    private readonly IDoctorOptionRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public DoctorOptionService(IDoctorOptionRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<DoctorSpecializationDto>> GetSpecializationsAsync(DoctorSpecializationQueryDto query) =>
        _repository.GetSpecializationsAsync(query);

    public async Task<DoctorSpecializationSaveResultDto> CreateUpdateSpecializationAsync(
        CreateUpdateDoctorSpecializationDto request)
    {
        request.SpecializationName = request.SpecializationName?.Trim();
        var result = await _repository.CreateUpdateSpecializationAsync(request, _currentUser.UserName);

        if (result.Result == DoctorOptionSaveStatus.DuplicateName)
            throw new ConflictException($"Specialization '{request.SpecializationName}' already exists.");

        return result;
    }

    public Task<IEnumerable<DoctorDepartmentDto>> GetDepartmentsAsync(DoctorDepartmentQueryDto query) =>
        _repository.GetDepartmentsAsync(query);

    public async Task<DoctorDepartmentSaveResultDto> CreateUpdateDepartmentAsync(
        CreateUpdateDoctorDepartmentDto request)
    {
        request.DepartmentName = request.DepartmentName?.Trim();
        var result = await _repository.CreateUpdateDepartmentAsync(request, _currentUser.UserName);

        if (result.Result == DoctorOptionSaveStatus.DuplicateName)
            throw new ConflictException($"Department '{request.DepartmentName}' already exists.");

        return result;
    }

    public Task<IEnumerable<SendReportCopyDto>> GetSendReportCopiesAsync(SendReportCopyQueryDto query) =>
        _repository.GetSendReportCopiesAsync(query);

    public async Task<SendReportCopySaveResultDto> CreateUpdateSendReportCopyAsync(
        CreateUpdateSendReportCopyDto request)
    {
        request.ReportName = request.ReportName?.Trim();
        var result = await _repository.CreateUpdateSendReportCopyAsync(request, _currentUser.UserName);

        if (result.Result == DoctorOptionSaveStatus.DuplicateName)
            throw new ConflictException($"Report copy option '{request.ReportName}' already exists.");

        return result;
    }
}
