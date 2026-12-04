using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.PrintSettings;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class PrintSettingsRepository : IPrintSettingsRepository
{
    private readonly IDbConnectionFactory _db;

    public PrintSettingsRepository(IDbConnectionFactory db) => _db = db;

    private async Task<IEnumerable<T>> ListAsync<T>(string procedure, object? parameters = null)
    {
        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
    }

    // the save SPs return (Result, Id)
    private async Task<PrintSaveResultDto> SaveAsync(string procedure, object parameters)
    {
        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<PrintSaveResultDto>(
            procedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public Task<IEnumerable<HeaderFooterDto>> GetHeaderFootersAsync(HeaderFooterQueryDto q) =>
        ListAsync<HeaderFooterDto>("dbo.usp_GetPrintHeaderFooter", new
        {
            CenterId = q.CenterId,
            RoleId = q.RoleId,
            TypeId = q.TypeId,
            IsHeader = q.IsHeader.HasValue ? q.IsHeader == 1 : (bool?)null
        });

    public Task<PrintSaveResultDto> SaveHeaderFooterAsync(SaveHeaderFooterDto r, string? modifiedBy) =>
        SaveAsync("dbo.usp_SavePrintHeaderFooter", new
        {
            HeaderId = r.HeaderId ?? 0,
            r.CenterId,
            r.RoleId,
            r.TypeId,
            IsHeader = r.IsHeader == 1,
            r.HeaderBody,
            IsActive = r.IsActive == 1,
            ModifiedBy = modifiedBy
        });

    public Task<IEnumerable<SequenceMappingDto>> GetSequenceMappingsAsync(PrintCenterQueryDto q) =>
        ListAsync<SequenceMappingDto>("dbo.usp_GetPrintSequenceMapping", new { q.CenterId });

    public Task<PrintSaveResultDto> SaveSequenceMappingAsync(SaveSequenceMappingDto r, string? modifiedBy) =>
        SaveAsync("dbo.usp_SavePrintSequenceMapping", new
        {
            MappingId = r.MappingId ?? 0,
            r.CenterId,
            r.RoleId,
            SequenceType = new DbString { Value = r.SequenceType, IsAnsi = true, Length = 20 },
            r.SequenceId,
            ModifiedBy = modifiedBy
        });

    public Task<IEnumerable<DoctorSignatureDto>> GetDoctorSignaturesAsync(PrintCenterQueryDto q) =>
        ListAsync<DoctorSignatureDto>("dbo.usp_GetDoctorSignatureMaster", new { q.CenterId });

    public Task<PrintSaveResultDto> SaveDoctorSignatureAsync(SaveDoctorSignatureDto r, string? modifiedBy) =>
        SaveAsync("dbo.usp_SaveDoctorSignature", new
        {
            SignatureId = r.SignatureId ?? 0,
            r.CenterId,
            r.DoctorId,
            r.XSign,
            r.YSign,
            r.Signature,
            ModifiedBy = modifiedBy
        });

    public Task<IEnumerable<LetterHeadDto>> GetLetterHeadsAsync(PrintCenterQueryDto q) =>
        ListAsync<LetterHeadDto>("dbo.usp_GetLetterHeadMaster", new { q.CenterId });

    public Task<PrintSaveResultDto> SaveLetterHeadAsync(SaveLetterHeadDto r, string? modifiedBy) =>
        SaveAsync("dbo.usp_SaveLetterHead", new
        {
            LetterHeadId = r.LetterHeadId ?? 0,
            r.CenterId,
            r.TypeId,
            r.PaddingLeft,
            r.PaddingRight,
            r.PaddingTop,
            r.PaddingBottom,
            r.Image,
            ModifiedBy = modifiedBy
        });

    public Task<IEnumerable<FooterRemarkDto>> GetFooterRemarksAsync() =>
        ListAsync<FooterRemarkDto>("dbo.usp_GetReportFooterRemarkMaster");

    public Task<PrintSaveResultDto> SaveFooterRemarkAsync(SaveFooterRemarkDto r, string? modifiedBy) =>
        SaveAsync("dbo.usp_SaveReportFooterRemark", new
        {
            RemarkId = r.RemarkId ?? 0,
            TestName = new DbString { Value = r.TestName, IsAnsi = true, Length = 100 },
            Remark = new DbString { Value = r.Remark, IsAnsi = true, Length = 500 },
            IsActive = r.IsActive == 1,
            ModifiedBy = modifiedBy
        });

    public Task<IEnumerable<NablLogoDto>> GetNablLogosAsync(PrintCenterQueryDto q) =>
        ListAsync<NablLogoDto>("dbo.usp_GetNablLogoMapping", new { q.CenterId });

    public Task<PrintSaveResultDto> SaveNablLogoAsync(SaveNablLogoDto r, string? modifiedBy) =>
        SaveAsync("dbo.usp_SaveNablLogoMapping", new
        {
            NablId = r.NablId ?? 0,
            r.CenterId,
            r.DepartmentId,
            r.InvestigationId,
            UseDefaultLogo = r.UseDefaultLogo == 1,
            ModifiedBy = modifiedBy
        });

    public async Task<LabReportSettingDto?> GetLabReportSettingAsync(int centerId) =>
        (await ListAsync<LabReportSettingDto>("dbo.usp_GetLabReportPrintSetting", new { CenterId = centerId }))
            .FirstOrDefault();

    public Task<PrintSaveResultDto> SaveLabReportSettingAsync(int centerId, string settingsJson, string? modifiedBy) =>
        SaveAsync("dbo.usp_SaveLabReportPrintSetting", new
        {
            CenterId = centerId,
            SettingsJson = settingsJson,
            ModifiedBy = modifiedBy
        });

    public async Task<int> SaveEditorImageAsync(
        string originalName, string filePath, string contentType, int fileSize, string? modifiedBy)
    {
        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<int>(
            "dbo.usp_SaveEditorImage",
            new
            {
                OriginalName = originalName,
                FilePath = new DbString { Value = filePath, IsAnsi = true, Length = 300 },
                ContentType = new DbString { Value = contentType, IsAnsi = true, Length = 50 },
                FileSize = fileSize,
                ModifiedBy = modifiedBy
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> DeleteAsync(string kind, int id)
    {
        using var connection = _db.CreateConnection();
        var rows = await connection.QuerySingleAsync<int>(
            "dbo.usp_DeletePrintSetting",
            new { Kind = new DbString { Value = kind, IsAnsi = true, Length = 20 }, Id = id },
            commandType: CommandType.StoredProcedure);
        return rows > 0;
    }
}
