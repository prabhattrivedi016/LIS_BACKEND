using LisBackend.Models.DTOs.PrintSettings;

namespace LisBackend.Services.Interfaces;

public interface IPrintSettingsService
{
    Task<IEnumerable<HeaderFooterDto>> GetHeaderFootersAsync(HeaderFooterQueryDto query);
    Task<PrintSaveResultDto> SaveHeaderFooterAsync(SaveHeaderFooterDto request);

    Task<IEnumerable<SequenceMappingDto>> GetSequenceMappingsAsync(PrintCenterQueryDto query);
    Task<PrintSaveResultDto> SaveSequenceMappingAsync(SaveSequenceMappingDto request);

    Task<IEnumerable<DoctorSignatureDto>> GetDoctorSignaturesAsync(PrintCenterQueryDto query);
    /// <summary>Throws ConflictException when the doctor already has a signature in the center.</summary>
    Task<PrintSaveResultDto> SaveDoctorSignatureAsync(SaveDoctorSignatureDto request);

    Task<IEnumerable<LetterHeadDto>> GetLetterHeadsAsync(PrintCenterQueryDto query);
    /// <summary>Throws ConflictException when the center already has a letter head of the type.</summary>
    Task<PrintSaveResultDto> SaveLetterHeadAsync(SaveLetterHeadDto request);

    Task<IEnumerable<FooterRemarkDto>> GetFooterRemarksAsync();
    /// <summary>Throws ConflictException when the test already has a footer remark.</summary>
    Task<PrintSaveResultDto> SaveFooterRemarkAsync(SaveFooterRemarkDto request);

    Task<IEnumerable<NablLogoDto>> GetNablLogosAsync(PrintCenterQueryDto query);
    Task<PrintSaveResultDto> SaveNablLogoAsync(SaveNablLogoDto request);

    /// <summary>The center's overridden settings (empty when none are saved).</summary>
    Task<Dictionary<string, string>> GetLabReportSettingAsync(int centerId);
    Task<PrintSaveResultDto> SaveLabReportSettingAsync(SaveLabReportSettingDto request);

    Task<bool> DeleteAsync(DeletePrintSettingDto request);
}
