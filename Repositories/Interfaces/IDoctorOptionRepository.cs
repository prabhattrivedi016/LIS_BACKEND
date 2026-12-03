using LisBackend.Models.DTOs.DoctorMaster;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Doctor Master dropdown masters: specializations, departments and send-report-copy options.</summary>
public interface IDoctorOptionRepository
{
    /// <summary>Runs dbo.usp_GetDoctorSpecializationMaster. Null filters mean "all".</summary>
    Task<IEnumerable<DoctorSpecializationDto>> GetSpecializationsAsync(DoctorSpecializationQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateDoctorSpecializationMaster. Id 0 = create.</summary>
    Task<DoctorSpecializationSaveResultDto> CreateUpdateSpecializationAsync(CreateUpdateDoctorSpecializationDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_GetDoctorDepartmentMaster. Null filters mean "all".</summary>
    Task<IEnumerable<DoctorDepartmentDto>> GetDepartmentsAsync(DoctorDepartmentQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateDoctorDepartmentMaster. Id 0 = create.</summary>
    Task<DoctorDepartmentSaveResultDto> CreateUpdateDepartmentAsync(CreateUpdateDoctorDepartmentDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_GetSendReportCopyMaster. Null filters mean "all".</summary>
    Task<IEnumerable<SendReportCopyDto>> GetSendReportCopiesAsync(SendReportCopyQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateSendReportCopyMaster. Id 0 = create.</summary>
    Task<SendReportCopySaveResultDto> CreateUpdateSendReportCopyAsync(CreateUpdateSendReportCopyDto request, string? modifiedBy);
}
