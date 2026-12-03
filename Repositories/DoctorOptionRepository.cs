using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.DoctorMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class DoctorOptionRepository : IDoctorOptionRepository
{
    private readonly IDbConnectionFactory _db;

    public DoctorOptionRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameter is BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    public async Task<IEnumerable<DoctorSpecializationDto>> GetSpecializationsAsync(DoctorSpecializationQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SpecializationId", query.SpecializationId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DoctorSpecializationDto>(
            "dbo.usp_GetDoctorSpecializationMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<DoctorSpecializationSaveResultDto> CreateUpdateSpecializationAsync(
        CreateUpdateDoctorSpecializationDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SpecializationId", request.SpecializationId ?? 0, DbType.Int32);
        parameters.Add("@SpecializationName", request.SpecializationName, DbType.AnsiString, size: 100);
        parameters.Add("@IsActive", ToBit(request.IsActive) ?? true, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<DoctorSpecializationSaveResultDto>(
            "dbo.usp_CreateUpdateDoctorSpecializationMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DoctorDepartmentDto>> GetDepartmentsAsync(DoctorDepartmentQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DepartmentId", query.DepartmentId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DoctorDepartmentDto>(
            "dbo.usp_GetDoctorDepartmentMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<DoctorDepartmentSaveResultDto> CreateUpdateDepartmentAsync(
        CreateUpdateDoctorDepartmentDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DepartmentId", request.DepartmentId ?? 0, DbType.Int32);
        parameters.Add("@DepartmentName", request.DepartmentName, DbType.AnsiString, size: 100);
        parameters.Add("@IsActive", ToBit(request.IsActive) ?? true, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<DoctorDepartmentSaveResultDto>(
            "dbo.usp_CreateUpdateDoctorDepartmentMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<SendReportCopyDto>> GetSendReportCopiesAsync(SendReportCopyQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SendReportId", query.SendReportId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<SendReportCopyDto>(
            "dbo.usp_GetSendReportCopyMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<SendReportCopySaveResultDto> CreateUpdateSendReportCopyAsync(
        CreateUpdateSendReportCopyDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SendReportId", request.SendReportId ?? 0, DbType.Int32);
        parameters.Add("@ReportName", request.ReportName, DbType.AnsiString, size: 100);
        parameters.Add("@IsActive", ToBit(request.IsActive) ?? true, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<SendReportCopySaveResultDto>(
            "dbo.usp_CreateUpdateSendReportCopyMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
