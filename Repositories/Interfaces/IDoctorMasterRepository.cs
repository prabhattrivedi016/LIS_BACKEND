using LisBackend.Models.DTOs.DoctorMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IDoctorMasterRepository
{
    /// <summary>Runs dbo.usp_GetDoctorMaster. Null filters mean "all".</summary>
    Task<IEnumerable<DoctorMasterDto>> GetDoctorMasterAsync(DoctorMasterQueryDto query);

    /// <summary>
    /// Runs dbo.usp_CreateUpdateDoctorMaster. DoctorId 0 = create, otherwise update.
    /// passwordHash is already hashed; null on update = keep the current one.
    /// </summary>
    Task<DoctorSaveResultDto> CreateUpdateDoctorAsync(CreateUpdateDoctorMasterDto request, string? passwordHash, string? modifiedBy);

    /// <summary>Runs dbo.usp_SearchDoctorMaster. Null filters mean "not applied".</summary>
    Task<IEnumerable<DoctorMasterDto>> SearchDoctorsAsync(SearchDoctorMasterQueryDto query);
}
