using LisBackend.Models.DTOs.ReferDoctorMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IReferDoctorMasterRepository
{
    /// <summary>Runs dbo.usp_GetReferDoctorMaster. Null filters mean "all".</summary>
    Task<IEnumerable<ReferDoctorMasterDto>> GetReferDoctorMasterAsync(ReferDoctorMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateReferDoctorMaster. ReferDoctorId 0 = create, otherwise update.</summary>
    Task<ReferDoctorSaveResultDto> CreateUpdateReferDoctorAsync(CreateUpdateReferDoctorMasterDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_SearchReferDoctorMaster. Null filters mean "not applied".</summary>
    Task<IEnumerable<ReferDoctorMasterDto>> SearchReferDoctorsAsync(SearchReferDoctorMasterQueryDto query);
}
