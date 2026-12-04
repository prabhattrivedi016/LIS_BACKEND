using LisBackend.Models.DTOs.ReferDoctorMaster;

namespace LisBackend.Services.Interfaces;

public interface IReferDoctorMasterService
{
    Task<IEnumerable<ReferDoctorMasterDto>> GetReferDoctorMasterAsync(ReferDoctorMasterQueryDto query);

    /// <summary>
    /// Creates (referDoctorId = 0) or updates a refer doctor. Throws ConflictException when another
    /// refer doctor of the center has the same name and contact.
    /// </summary>
    Task<ReferDoctorSaveResultDto> CreateUpdateReferDoctorAsync(CreateUpdateReferDoctorMasterDto request);

    /// <summary>Search (HTTP QUERY); every filter is optional.</summary>
    Task<IEnumerable<ReferDoctorMasterDto>> SearchReferDoctorsAsync(SearchReferDoctorMasterQueryDto query);
}
