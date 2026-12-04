using System.Text.Json;
using LisBackend.Exceptions;
using LisBackend.Models.DTOs.PrintSettings;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class PrintSettingsService : IPrintSettingsService
{
    private readonly IPrintSettingsRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public PrintSettingsService(IPrintSettingsRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    private string? User => _currentUser.UserName;

    // the save SPs answer -2 for a duplicate: 409 with this message
    private static PrintSaveResultDto ThrowOnDuplicate(PrintSaveResultDto result, string message) =>
        result.Result == -2 ? throw new ConflictException(message) : result;

    public Task<IEnumerable<HeaderFooterDto>> GetHeaderFootersAsync(HeaderFooterQueryDto query) =>
        _repository.GetHeaderFootersAsync(query);

    public async Task<PrintSaveResultDto> SaveHeaderFooterAsync(SaveHeaderFooterDto request) =>
        ThrowOnDuplicate(await _repository.SaveHeaderFooterAsync(request, User),
            "A header / footer already exists for this center, role and type.");

    public Task<IEnumerable<SequenceMappingDto>> GetSequenceMappingsAsync(PrintCenterQueryDto query) =>
        _repository.GetSequenceMappingsAsync(query);

    public async Task<PrintSaveResultDto> SaveSequenceMappingAsync(SaveSequenceMappingDto request)
    {
        request.SequenceType = request.SequenceType?.Trim();
        return ThrowOnDuplicate(await _repository.SaveSequenceMappingAsync(request, User),
            "A sequence is already mapped for this center, role and type.");
    }

    public Task<IEnumerable<DoctorSignatureDto>> GetDoctorSignaturesAsync(PrintCenterQueryDto query) =>
        _repository.GetDoctorSignaturesAsync(query);

    public async Task<PrintSaveResultDto> SaveDoctorSignatureAsync(SaveDoctorSignatureDto request) =>
        ThrowOnDuplicate(await _repository.SaveDoctorSignatureAsync(request, User),
            "This doctor already has a signature in this center.");

    public Task<IEnumerable<LetterHeadDto>> GetLetterHeadsAsync(PrintCenterQueryDto query) =>
        _repository.GetLetterHeadsAsync(query);

    public async Task<PrintSaveResultDto> SaveLetterHeadAsync(SaveLetterHeadDto request) =>
        ThrowOnDuplicate(await _repository.SaveLetterHeadAsync(request, User),
            "This center already has a letter head of this type.");

    public Task<IEnumerable<FooterRemarkDto>> GetFooterRemarksAsync() => _repository.GetFooterRemarksAsync();

    public async Task<PrintSaveResultDto> SaveFooterRemarkAsync(SaveFooterRemarkDto request)
    {
        request.TestName = request.TestName?.Trim();
        request.Remark = request.Remark?.Trim();
        return ThrowOnDuplicate(await _repository.SaveFooterRemarkAsync(request, User),
            $"'{request.TestName}' already has a footer remark.");
    }

    public Task<IEnumerable<NablLogoDto>> GetNablLogosAsync(PrintCenterQueryDto query) =>
        _repository.GetNablLogosAsync(query);

    public async Task<PrintSaveResultDto> SaveNablLogoAsync(SaveNablLogoDto request) =>
        ThrowOnDuplicate(await _repository.SaveNablLogoAsync(request, User),
            "A NABL logo setting already exists for this center, department and test.");

    public async Task<Dictionary<string, string>> GetLabReportSettingAsync(int centerId)
    {
        var row = await _repository.GetLabReportSettingAsync(centerId);
        return string.IsNullOrWhiteSpace(row?.SettingsJson)
            ? []
            : JsonSerializer.Deserialize<Dictionary<string, string>>(row.SettingsJson) ?? [];
    }

    public Task<PrintSaveResultDto> SaveLabReportSettingAsync(SaveLabReportSettingDto request)
    {
        // only the overridden settings are kept ("" = use the default)
        var overrides = (request.Settings ?? [])
            .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
            .ToDictionary(kv => kv.Key, kv => kv.Value.Trim());
        return _repository.SaveLabReportSettingAsync(
            request.CenterId!.Value, JsonSerializer.Serialize(overrides), User);
    }

    public Task<bool> DeleteAsync(DeletePrintSettingDto request) =>
        _repository.DeleteAsync(request.Kind!, request.Id!.Value);
}
