using LisBackend.Models.DTOs.DoctorMaster;

namespace LisBackend.Services.Interfaces;

public interface IDoctorMasterService
{
    Task<IEnumerable<DoctorMasterDto>> GetDoctorMasterAsync(DoctorMasterQueryDto query);

    /// <summary>
    /// Creates (doctorId = 0) or updates a doctor; the password is hashed here.
    /// Throws ConflictException when the user name is already used, or another doctor of the
    /// center has the same name and contact.
    /// </summary>
    Task<DoctorSaveResultDto> CreateUpdateDoctorAsync(CreateUpdateDoctorMasterDto request);

    /// <summary>Search (HTTP QUERY); every filter is optional.</summary>
    Task<IEnumerable<DoctorMasterDto>> SearchDoctorsAsync(SearchDoctorMasterQueryDto query);
}
