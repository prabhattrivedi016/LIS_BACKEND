using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.HistoPathology;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class HistoPathologyRepository : IHistoPathologyRepository
{
    private readonly IDbConnectionFactory _db;

    public HistoPathologyRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameters are BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    // 0 from the client = none
    private static int? NullIfZero(int? value) => value is > 0 ? value : null;

    private async Task<IEnumerable<T>> ListAsync<T>(string procedure, DynamicParameters parameters)
    {
        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
    }

    // the save SPs return (Result, Id)
    private async Task<HistoSaveResultDto> SaveAsync(string procedure, DynamicParameters parameters)
    {
        using var connection = _db.CreateConnection();
        var (result, id) = await connection.QuerySingleAsync<(int, int)>(
            procedure, parameters, commandType: CommandType.StoredProcedure);
        return new HistoSaveResultDto { Result = (HistoSaveStatus)result, Id = id };
    }

    public Task<IEnumerable<HistoOptionDto>> GetOptionsAsync(HistoOptionQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@OptionId", query.Id, DbType.Int32);
        parameters.Add("@OptionType", query.OptionType, DbType.AnsiString, size: 20);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<HistoOptionDto>("dbo.usp_GetHistoOptionMaster", parameters);
    }

    public Task<HistoSaveResultDto> CreateUpdateOptionAsync(CreateUpdateHistoOptionDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@OptionId", request.OptionId ?? 0, DbType.Int32);
        parameters.Add("@OptionType", request.OptionType, DbType.AnsiString, size: 20);
        parameters.Add("@OptionName", request.OptionName, DbType.String, size: 100);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateHistoOptionMaster", parameters);
    }

    public Task<IEnumerable<StainDto>> GetStainsAsync(int? stainId, int? isActive)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@StainId", stainId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(isActive), DbType.Boolean);
        return ListAsync<StainDto>("dbo.usp_GetStainMaster", parameters);
    }

    public Task<HistoSaveResultDto> CreateUpdateStainAsync(CreateUpdateStainDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@StainId", request.StainId ?? 0, DbType.Int32);
        parameters.Add("@StainName", request.StainName, DbType.String, size: 100);
        parameters.Add("@StainCode", request.StainCode, DbType.AnsiString, size: 10);
        parameters.Add("@StainTypeId", NullIfZero(request.StainTypeId), DbType.Int32);
        parameters.Add("@Charge", request.Charge ?? 0, DbType.Decimal, precision: 10, scale: 2);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateStainMaster", parameters);
    }

    public Task<IEnumerable<SpecimenSiteDto>> GetSpecimenSitesAsync(int? specimenSiteId, int? isActive)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SpecimenSiteId", specimenSiteId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(isActive), DbType.Boolean);
        return ListAsync<SpecimenSiteDto>("dbo.usp_GetSpecimenSiteMaster", parameters);
    }

    public Task<HistoSaveResultDto> CreateUpdateSpecimenSiteAsync(CreateUpdateSpecimenSiteDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SpecimenSiteId", request.SpecimenSiteId ?? 0, DbType.Int32);
        parameters.Add("@SiteName", request.SiteName, DbType.String, size: 100);
        parameters.Add("@SiteCode", request.SiteCode, DbType.AnsiString, size: 10);
        parameters.Add("@SnomedCode", request.SnomedCode, DbType.AnsiString, size: 18);
        parameters.Add("@FixativeId", NullIfZero(request.FixativeId), DbType.Int32);
        parameters.Add("@DefaultTemplateId", NullIfZero(request.DefaultTemplateId), DbType.Int32);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateSpecimenSiteMaster", parameters);
    }

    public Task<IEnumerable<HistoReportTemplateDto>> GetReportTemplatesAsync(HistoReportTemplateQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@TemplateId", query.Id, DbType.Int32);
        parameters.Add("@SpecimenSiteId", query.SpecimenSiteId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<HistoReportTemplateDto>("dbo.usp_GetHistoReportTemplate", parameters);
    }

    public Task<HistoSaveResultDto> CreateUpdateReportTemplateAsync(
        CreateUpdateHistoReportTemplateDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@TemplateId", request.TemplateId ?? 0, DbType.Int32);
        parameters.Add("@TemplateName", request.TemplateName, DbType.String, size: 100);
        parameters.Add("@SpecimenSiteId", NullIfZero(request.SpecimenSiteId), DbType.Int32);
        parameters.Add("@GrossTemplate", request.GrossTemplate, DbType.String, size: -1);
        parameters.Add("@MicroscopyTemplate", request.MicroscopyTemplate, DbType.String, size: -1);
        parameters.Add("@DiagnosisTemplate", request.DiagnosisTemplate, DbType.String, size: -1);
        parameters.Add("@HasSynopticChecklist", request.HasSynopticChecklist == 1, DbType.Boolean);
        // ids in pick order, "1,4,2"
        parameters.Add("@StainIds", string.Join(',', request.StainIds ?? []), DbType.AnsiString, size: -1);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateHistoReportTemplate", parameters);
    }
}
