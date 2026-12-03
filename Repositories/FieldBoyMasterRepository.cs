using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.FieldBoyMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class FieldBoyMasterRepository : IFieldBoyMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public FieldBoyMasterRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameters are BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    public async Task<IEnumerable<FieldBoyMasterDto>> GetFieldBoyMasterAsync(FieldBoyMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FieldBoyId", query.FieldBoyId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<FieldBoyMasterDto>(
            "dbo.usp_GetFieldBoyMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<FieldBoySaveResultDto> CreateUpdateFieldBoyAsync(
        CreateUpdateFieldBoyMasterDto request, string? modifiedBy, string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FieldBoyId", request.FieldBoyId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@FieldBoyCode", request.FieldBoyCode, DbType.AnsiString, size: 20);
        parameters.Add("@FullName", request.FullName, DbType.AnsiString, size: 100);
        parameters.Add("@Mobile", request.Mobile, DbType.AnsiString, size: 10);
        parameters.Add("@Email", request.Email ?? "", DbType.AnsiString, size: 100);
        parameters.Add("@IsMobileVerified", request.IsMobileVerified == 1, DbType.Boolean);
        parameters.Add("@IsEmailVerified", request.IsEmailVerified == 1, DbType.Boolean);
        parameters.Add("@ServicePincodes", request.ServicePincodes, DbType.AnsiString, size: 500);
        parameters.Add("@VehicleNumber", request.VehicleNumber ?? "", DbType.AnsiString, size: 15);
        parameters.Add("@IsVehicleVerified", request.IsVehicleVerified == 1, DbType.Boolean);
        parameters.Add("@IdProof", request.IdProof, DbType.AnsiString, size: 50);
        parameters.Add("@MaxVisitsPerDay", request.MaxVisitsPerDay, DbType.Int32);
        parameters.Add("@ShiftId", request.ShiftId, DbType.Int32);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<FieldBoySaveResultDto>(
            "dbo.usp_CreateUpdateFieldBoyMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<FieldBoyShiftDto>> GetShiftsAsync(FieldBoyShiftQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ShiftId", query.ShiftId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<FieldBoyShiftDto>(
            "dbo.usp_GetFieldBoyShiftMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<FieldBoyShiftSaveResultDto> CreateUpdateShiftAsync(
        CreateUpdateFieldBoyShiftDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ShiftId", request.ShiftId ?? 0, DbType.Int32);
        parameters.Add("@StartTime", TimeSpan.Parse(request.StartTime!), DbType.Time);
        parameters.Add("@EndTime", TimeSpan.Parse(request.EndTime!), DbType.Time);
        parameters.Add("@IsActive", ToBit(request.IsActive) ?? true, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<FieldBoyShiftSaveResultDto>(
            "dbo.usp_CreateUpdateFieldBoyShiftMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
