using LisBackend.Models.DTOs.PrintSettings;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Print Settings: header-footer, sequence mapping, doctor signature, letter head, footer remark, NABL logo, lab report settings.</summary>
public interface IPrintSettingsRepository
{
    Task<IEnumerable<HeaderFooterDto>> GetHeaderFootersAsync(HeaderFooterQueryDto query);
    Task<PrintSaveResultDto> SaveHeaderFooterAsync(SaveHeaderFooterDto request, string? modifiedBy);

    Task<IEnumerable<SequenceMappingDto>> GetSequenceMappingsAsync(PrintCenterQueryDto query);
    Task<PrintSaveResultDto> SaveSequenceMappingAsync(SaveSequenceMappingDto request, string? modifiedBy);

    Task<IEnumerable<DoctorSignatureDto>> GetDoctorSignaturesAsync(PrintCenterQueryDto query);
    Task<PrintSaveResultDto> SaveDoctorSignatureAsync(SaveDoctorSignatureDto request, string? modifiedBy);

    Task<IEnumerable<LetterHeadDto>> GetLetterHeadsAsync(PrintCenterQueryDto query);
    Task<PrintSaveResultDto> SaveLetterHeadAsync(SaveLetterHeadDto request, string? modifiedBy);

    Task<IEnumerable<FooterRemarkDto>> GetFooterRemarksAsync();
    Task<PrintSaveResultDto> SaveFooterRemarkAsync(SaveFooterRemarkDto request, string? modifiedBy);

    Task<IEnumerable<NablLogoDto>> GetNablLogosAsync(PrintCenterQueryDto query);
    Task<PrintSaveResultDto> SaveNablLogoAsync(SaveNablLogoDto request, string? modifiedBy);

    Task<LabReportSettingDto?> GetLabReportSettingAsync(int centerId);
    Task<PrintSaveResultDto> SaveLabReportSettingAsync(int centerId, string settingsJson, string? modifiedBy);

    /// <summary>Records an uploaded editor image (dbo.usp_SaveEditorImage); returns its imageId.</summary>
    Task<int> SaveEditorImageAsync(string originalName, string filePath, string contentType, int fileSize, string? modifiedBy);

    /// <summary>Deletes one row; false when it does not exist.</summary>
    Task<bool> DeleteAsync(string kind, int id);
}
