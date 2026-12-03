using LisBackend.Models.DTOs.SequenceMaster;

namespace LisBackend.Services.Interfaces;

public interface ISequenceMasterService
{
    Task<IEnumerable<SequenceMasterDto>> GetSequenceMasterAsync(SequenceMasterQueryDto query);

    /// <summary>
    /// Creates (sequenceId = 0) or updates a sequence. Throws ConflictException when the
    /// name is already used by another sequence of the same center.
    /// </summary>
    Task<SequenceSaveResultDto> CreateUpdateSequenceAsync(CreateUpdateSequenceMasterDto request, string? ipAddress);
}
