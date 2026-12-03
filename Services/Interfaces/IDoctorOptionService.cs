using LisBackend.Models.DTOs.DoctorMaster;

namespace LisBackend.Services.Interfaces;

/// <summary>Doctor Master dropdown masters: specializations, departments and send-report-copy options.</summary>
public interface IDoctorOptionService
{
    Task<IEnumerable<DoctorSpecializationDto>> GetSpecializationsAsync(DoctorSpecializationQueryDto query);

    /// <summary>Creates (id 0) or updates a specialization. Throws ConflictException on a duplicate name.</summary>
    Task<DoctorSpecializationSaveResultDto> CreateUpdateSpecializationAsync(CreateUpdateDoctorSpecializationDto request);

    Task<IEnumerable<DoctorDepartmentDto>> GetDepartmentsAsync(DoctorDepartmentQueryDto query);

    /// <summary>Creates (id 0) or updates a department. Throws ConflictException on a duplicate name.</summary>
    Task<DoctorDepartmentSaveResultDto> CreateUpdateDepartmentAsync(CreateUpdateDoctorDepartmentDto request);

    Task<IEnumerable<SendReportCopyDto>> GetSendReportCopiesAsync(SendReportCopyQueryDto query);

    /// <summary>Creates (id 0) or updates a send-report-copy option. Throws ConflictException on a duplicate name.</summary>
    Task<SendReportCopySaveResultDto> CreateUpdateSendReportCopyAsync(CreateUpdateSendReportCopyDto request);
}
