using LisBackend.Models.DTOs.LabMaster;

namespace LisBackend.Services.Interfaces;

public interface ILabMasterService
{
    Task<IEnumerable<SampleContainerColorDto>> GetContainerColorsAsync(LabMasterQueryDto query);
    Task<IEnumerable<SampleTypeDto>> GetSampleTypesAsync(LabMasterQueryDto query);
    /// <summary>Throws ConflictException when the name is already used.</summary>
    Task<LabSaveResultDto> CreateUpdateSampleTypeAsync(CreateUpdateSampleTypeDto request);

    Task<IEnumerable<LabOptionDto>> GetOptionsAsync(LabOptionQueryDto query);
    /// <summary>Throws ConflictException when the name is already used for the type.</summary>
    Task<LabSaveResultDto> CreateUpdateOptionAsync(CreateUpdateLabOptionDto request);

    Task<IEnumerable<InvestigationDto>> GetInvestigationsAsync(InvestigationQueryDto query);
    Task<IEnumerable<InvestigationCommentDto>> GetInvestigationCommentsAsync(InvestigationCommentQueryDto query);
    /// <summary>Throws ConflictException when the comment name is already used for the investigation.</summary>
    Task<LabSaveResultDto> CreateUpdateInvestigationCommentAsync(CreateUpdateInvestigationCommentDto request);
}
