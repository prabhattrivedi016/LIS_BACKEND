using System.ComponentModel.DataAnnotations;
using LisBackend.Exceptions;
using LisBackend.Models.DTOs.HistoPathology;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class HistoPathologyService : IHistoPathologyService
{
    private readonly IHistoPathologyRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public HistoPathologyService(IHistoPathologyRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    // trimmed text; blank = null
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    // empty rich-text editor HTML ("<p>&nbsp;</p>") = null
    private static string? CleanHtml(string? html)
    {
        var value = Clean(html);
        if (value is null) return null;
        var text = System.Text.RegularExpressions.Regex.Replace(value, "<[^>]*>|&nbsp;", "");
        return string.IsNullOrWhiteSpace(text) && !value.Contains("<img", StringComparison.OrdinalIgnoreCase)
            ? null : value;
    }

    public Task<IEnumerable<HistoOptionDto>> GetOptionsAsync(HistoOptionQueryDto query) =>
        _repository.GetOptionsAsync(query);

    public async Task<HistoSaveResultDto> CreateUpdateOptionAsync(CreateUpdateHistoOptionDto request)
    {
        request.OptionName = request.OptionName?.Trim();
        var result = await _repository.CreateUpdateOptionAsync(request, _currentUser.UserName);
        if (result.Result == HistoSaveStatus.DuplicateName)
            throw new ConflictException(
                $"{(request.OptionType == "fixative" ? "Fixative" : "Stain type")} '{request.OptionName}' already exists.");
        return result;
    }

    public Task<IEnumerable<StainDto>> GetStainsAsync(int? stainId, int? isActive) =>
        _repository.GetStainsAsync(stainId, isActive);

    private void NormalizeStain(CreateUpdateStainDto request)
    {
        request.StainName = request.StainName?.Trim();
        request.StainCode = Clean(request.StainCode)?.ToUpperInvariant();
    }

    // the duplicate message for a save result, or null; frontend maps "Code ..." to the code field
    private static string? StainConflict(HistoSaveStatus status, CreateUpdateStainDto request) => status switch
    {
        HistoSaveStatus.DuplicateName => $"Stain / marker '{request.StainName}' already exists.",
        HistoSaveStatus.DuplicateCode => $"Code '{request.StainCode}' is already used by another stain.",
        _ => null
    };

    public async Task<HistoSaveResultDto> CreateUpdateStainAsync(CreateUpdateStainDto request)
    {
        NormalizeStain(request);
        var result = await _repository.CreateUpdateStainAsync(request, _currentUser.UserName);
        if (StainConflict(result.Result, request) is { } conflict)
            throw new ConflictException(conflict);
        return result;
    }

    public async Task<ImportStainResultDto> ImportStainsAsync(ImportStainDto request)
    {
        var outcome = new ImportStainResultDto();
        // stain types by name; a new name in the sheet is added to the Type list
        var types = (await _repository.GetOptionsAsync(new HistoOptionQueryDto { OptionType = "stainType" }))
            .ToDictionary(o => o.OptionName ?? "", o => o.OptionId, StringComparer.OrdinalIgnoreCase);

        foreach (var row in request.Rows ?? [])
        {
            var prefix = $"Row {row.RowNo}: ";
            var stain = new CreateUpdateStainDto
            {
                StainId = 0,
                StainName = row.StainName,
                StainCode = row.StainCode,
                Charge = row.Charge ?? 0,
                IsActive = row.IsActive ?? 1,
            };
            var problems = new List<ValidationResult>();
            if (!Validator.TryValidateObject(stain, new ValidationContext(stain), problems, validateAllProperties: true))
            {
                outcome.Errors.Add(prefix + problems[0].ErrorMessage);
                continue;
            }

            var typeName = Clean(row.StainTypeName);
            if (typeName is not null)
            {
                if (typeName.Length > 100)
                {
                    outcome.Errors.Add(prefix + "Type can be at most 100 characters.");
                    continue;
                }
                if (!types.TryGetValue(typeName, out var typeId))
                {
                    var added = await _repository.CreateUpdateOptionAsync(
                        new CreateUpdateHistoOptionDto { OptionId = 0, OptionType = "stainType", OptionName = typeName, IsActive = 1 },
                        _currentUser.UserName);
                    typeId = added.Id;
                    types[typeName] = typeId;
                }
                stain.StainTypeId = typeId;
            }

            NormalizeStain(stain);
            var result = await _repository.CreateUpdateStainAsync(stain, _currentUser.UserName);
            if (result.Result == HistoSaveStatus.Created)
                outcome.Added++;
            else
                outcome.Errors.Add(prefix + (StainConflict(result.Result, stain)
                    ?? $"Type '{typeName}' is inactive."));
        }
        return outcome;
    }

    public Task<IEnumerable<SpecimenSiteDto>> GetSpecimenSitesAsync(int? specimenSiteId, int? isActive) =>
        _repository.GetSpecimenSitesAsync(specimenSiteId, isActive);

    public async Task<HistoSaveResultDto> CreateUpdateSpecimenSiteAsync(CreateUpdateSpecimenSiteDto request)
    {
        request.SiteName = request.SiteName?.Trim();
        request.SiteCode = Clean(request.SiteCode)?.ToUpperInvariant();
        request.SnomedCode = Clean(request.SnomedCode);
        var result = await _repository.CreateUpdateSpecimenSiteAsync(request, _currentUser.UserName);
        return result.Result switch
        {
            HistoSaveStatus.DuplicateName =>
                throw new ConflictException($"Specimen site '{request.SiteName}' already exists."),
            HistoSaveStatus.DuplicateCode =>
                throw new ConflictException($"Code '{request.SiteCode}' is already used by another site."),
            HistoSaveStatus.DuplicateSnomedCode =>
                throw new ConflictException($"SNOMED CT code '{request.SnomedCode}' is already used by another site."),
            _ => result
        };
    }

    public Task<IEnumerable<HistoReportTemplateDto>> GetReportTemplatesAsync(HistoReportTemplateQueryDto query) =>
        _repository.GetReportTemplatesAsync(query);

    public async Task<HistoSaveResultDto> CreateUpdateReportTemplateAsync(CreateUpdateHistoReportTemplateDto request)
    {
        request.TemplateName = request.TemplateName?.Trim();
        request.GrossTemplate = CleanHtml(request.GrossTemplate);
        request.MicroscopyTemplate = CleanHtml(request.MicroscopyTemplate);
        request.DiagnosisTemplate = CleanHtml(request.DiagnosisTemplate);
        var result = await _repository.CreateUpdateReportTemplateAsync(request, _currentUser.UserName);
        if (result.Result == HistoSaveStatus.DuplicateName)
            throw new ConflictException($"Template '{request.TemplateName}' already exists.");
        return result;
    }
}
