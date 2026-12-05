using LisBackend.Models.DTOs.HistoPathology;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Histo Pathology: fixative / stain type options, stains, specimen sites, report templates.</summary>
public interface IHistoPathologyRepository
{
    Task<IEnumerable<HistoOptionDto>> GetOptionsAsync(HistoOptionQueryDto query);
    Task<HistoSaveResultDto> CreateUpdateOptionAsync(CreateUpdateHistoOptionDto request, string? modifiedBy);

    Task<IEnumerable<StainDto>> GetStainsAsync(int? stainId, int? isActive);
    Task<HistoSaveResultDto> CreateUpdateStainAsync(CreateUpdateStainDto request, string? modifiedBy);

    Task<IEnumerable<SpecimenSiteDto>> GetSpecimenSitesAsync(int? specimenSiteId, int? isActive);
    Task<HistoSaveResultDto> CreateUpdateSpecimenSiteAsync(CreateUpdateSpecimenSiteDto request, string? modifiedBy);

    Task<IEnumerable<HistoReportTemplateDto>> GetReportTemplatesAsync(HistoReportTemplateQueryDto query);
    Task<HistoSaveResultDto> CreateUpdateReportTemplateAsync(
        CreateUpdateHistoReportTemplateDto request, string? modifiedBy);
}
