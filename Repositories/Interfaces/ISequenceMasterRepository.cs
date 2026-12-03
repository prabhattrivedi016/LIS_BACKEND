using LisBackend.Models.DTOs.SequenceMaster;

namespace LisBackend.Repositories.Interfaces;

public interface ISequenceMasterRepository
{
    /// <summary>Runs dbo.usp_GetSequenceMaster. Null filters mean "all".</summary>
    Task<IEnumerable<SequenceMasterDto>> GetSequenceMasterAsync(SequenceMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateSequenceMaster. SequenceId 0 = create, otherwise update.</summary>
    Task<SequenceSaveResultDto> CreateUpdateSequenceAsync(
        CreateUpdateSequenceMasterDto request, string? modifiedBy, string? ipAddress);
}
