using LisBackend.Models.DTOs.FieldBoyMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IFieldBoyMasterRepository
{
    /// <summary>Runs dbo.usp_GetFieldBoyMaster. Null filters mean "all".</summary>
    Task<IEnumerable<FieldBoyMasterDto>> GetFieldBoyMasterAsync(FieldBoyMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateFieldBoyMaster. FieldBoyId 0 = create, otherwise update.</summary>
    Task<FieldBoySaveResultDto> CreateUpdateFieldBoyAsync(
        CreateUpdateFieldBoyMasterDto request, string? modifiedBy, string? ipAddress);

    /// <summary>Runs dbo.usp_GetFieldBoyShiftMaster.</summary>
    Task<IEnumerable<FieldBoyShiftDto>> GetShiftsAsync(FieldBoyShiftQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateFieldBoyShiftMaster. ShiftId 0 = create, otherwise update.</summary>
    Task<FieldBoyShiftSaveResultDto> CreateUpdateShiftAsync(CreateUpdateFieldBoyShiftDto request, string? modifiedBy);
}
