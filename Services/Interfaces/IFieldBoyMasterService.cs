using LisBackend.Models.DTOs.FieldBoyMaster;

namespace LisBackend.Services.Interfaces;

public interface IFieldBoyMasterService
{
    Task<IEnumerable<FieldBoyMasterDto>> GetFieldBoyMasterAsync(FieldBoyMasterQueryDto query);

    /// <summary>
    /// Creates (fieldBoyId = 0) or updates a field boy. Throws ConflictException when the code is
    /// already used by another field boy of the same center.
    /// </summary>
    Task<FieldBoySaveResultDto> CreateUpdateFieldBoyAsync(CreateUpdateFieldBoyMasterDto request, string? ipAddress);

    Task<IEnumerable<FieldBoyShiftDto>> GetShiftsAsync(FieldBoyShiftQueryDto query);

    /// <summary>Creates (shiftId = 0) or updates a shift. Throws ConflictException for a duplicate start-end pair.</summary>
    Task<FieldBoyShiftSaveResultDto> CreateUpdateShiftAsync(CreateUpdateFieldBoyShiftDto request);
}
