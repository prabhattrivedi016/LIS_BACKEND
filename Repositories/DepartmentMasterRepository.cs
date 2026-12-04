using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.DepartmentMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class DepartmentMasterRepository : IDepartmentMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public DepartmentMasterRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameters are BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    public async Task<IEnumerable<DepartmentMasterDto>> GetDepartmentsAsync(DepartmentMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DepartmentId", query.DepartmentId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DepartmentMasterDto>(
            "dbo.usp_GetDepartmentMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<DepartmentSaveResultDto> CreateUpdateDepartmentAsync(
        CreateUpdateDepartmentMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DepartmentId", request.DepartmentId ?? 0, DbType.Int32);
        parameters.Add("@DepartmentName", request.DepartmentName, DbType.AnsiString, size: 100);
        parameters.Add("@DepartmentCode", request.DepartmentCode, DbType.AnsiString, size: 10);
        parameters.Add("@ReportFormatId", request.ReportFormatId, DbType.Int32);
        parameters.Add("@HeadId", request.HeadId, DbType.Int32);
        parameters.Add("@PrintOnSeparatePage", ToBit(request.PrintOnSeparatePage) ?? true, DbType.Boolean);
        parameters.Add("@PrintPatientPhoto", ToBit(request.PrintPatientPhoto) ?? true, DbType.Boolean);
        parameters.Add("@ReportFooterNote", request.ReportFooterNote, DbType.AnsiString, size: 500);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<DepartmentSaveResultDto>(
            "dbo.usp_CreateUpdateDepartmentMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DepartmentOptionDto>> GetOptionsAsync(DepartmentOptionQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@OptionId", query.OptionId, DbType.Int32);
        parameters.Add("@OptionType", string.IsNullOrWhiteSpace(query.OptionType) ? null : query.OptionType,
            DbType.AnsiString, size: 20);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DepartmentOptionDto>(
            "dbo.usp_GetDepartmentOptionMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<DepartmentOptionSaveResultDto> CreateUpdateOptionAsync(
        CreateUpdateDepartmentOptionDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@OptionId", request.OptionId ?? 0, DbType.Int32);
        parameters.Add("@OptionType", request.OptionType, DbType.AnsiString, size: 20);
        parameters.Add("@OptionName", request.OptionName, DbType.AnsiString, size: 100);
        parameters.Add("@IsActive", ToBit(request.IsActive) ?? true, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<DepartmentOptionSaveResultDto>(
            "dbo.usp_CreateUpdateDepartmentOptionMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DepartmentMasterDto>> SearchDepartmentsAsync(SearchDepartmentMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FromDate", SqlSearch.Date(query.FromDate), DbType.Date);
        parameters.Add("@ToDate", SqlSearch.Date(query.ToDate), DbType.Date);
        parameters.Add("@DepartmentName", SqlSearch.Like(query.DepartmentName), DbType.AnsiString, size: 100);
        parameters.Add("@DepartmentCode", SqlSearch.Like(query.DepartmentCode), DbType.AnsiString, size: 10);
        parameters.Add("@ReportFormatId", query.ReportFormatId, DbType.Int32);
        parameters.Add("@HeadId", query.HeadId, DbType.Int32);
        parameters.Add("@IsActive", SqlSearch.Bit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DepartmentMasterDto>(
            "dbo.usp_SearchDepartmentMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
