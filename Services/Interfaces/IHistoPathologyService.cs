using LisBackend.Models.DTOs.HistoPathology;

namespace LisBackend.Services.Interfaces;

public interface IHistoPathologyService
{
    Task<IEnumerable<HistoOptionDto>> GetOptionsAsync(HistoOptionQueryDto query);
    /// <summary>Throws ConflictException when the name is already used for the type.</summary>
    Task<HistoSaveResultDto> CreateUpdateOptionAsync(CreateUpdateHistoOptionDto request);

    Task<IEnumerable<StainDto>> GetStainsAsync(int? stainId, int? isActive);
    /// <summary>Throws ConflictException when the name or code is already used.</summary>
    Task<HistoSaveResultDto> CreateUpdateStainAsync(CreateUpdateStainDto request);
    /// <summary>Adds each row as a new stain; rows that fail are reported, not thrown.</summary>
    Task<ImportStainResultDto> ImportStainsAsync(ImportStainDto request);

    Task<IEnumerable<SpecimenSiteDto>> GetSpecimenSitesAsync(int? specimenSiteId, int? isActive);
    /// <summary>Throws ConflictException when the name, code or SNOMED code is already used.</summary>
    Task<HistoSaveResultDto> CreateUpdateSpecimenSiteAsync(CreateUpdateSpecimenSiteDto request);

    Task<IEnumerable<HistoReportTemplateDto>> GetReportTemplatesAsync(HistoReportTemplateQueryDto query);
    /// <summary>Throws ConflictException when the name is already used.</summary>
    Task<HistoSaveResultDto> CreateUpdateReportTemplateAsync(CreateUpdateHistoReportTemplateDto request);
}
