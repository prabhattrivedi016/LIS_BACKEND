using LisBackend.Models.DTOs.LabMaster;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Lab Master: sample types, test methods / sample rejections / sample remarks, investigation comments.</summary>
public interface ILabMasterRepository
{
    Task<IEnumerable<SampleContainerColorDto>> GetContainerColorsAsync(LabMasterQueryDto query);
    Task<IEnumerable<SampleTypeDto>> GetSampleTypesAsync(LabMasterQueryDto query);
    Task<LabSaveResultDto> CreateUpdateSampleTypeAsync(CreateUpdateSampleTypeDto request, string? modifiedBy);

    Task<IEnumerable<LabOptionDto>> GetOptionsAsync(LabOptionQueryDto query);
    Task<LabSaveResultDto> CreateUpdateOptionAsync(CreateUpdateLabOptionDto request, string? modifiedBy);

    Task<IEnumerable<InvestigationDto>> GetInvestigationsAsync(InvestigationQueryDto query);
    Task<IEnumerable<InvestigationCommentDto>> GetInvestigationCommentsAsync(InvestigationCommentQueryDto query);
    Task<LabSaveResultDto> CreateUpdateInvestigationCommentAsync(
        CreateUpdateInvestigationCommentDto request, string? modifiedBy);
}
