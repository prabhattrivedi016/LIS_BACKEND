using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.DiscountApprovalMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class DiscountApprovalMasterRepository : IDiscountApprovalMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public DiscountApprovalMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<DiscountApprovalMasterDto>> GetDiscountApprovalMasterAsync(
        DiscountApprovalMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DiscountApprovalId", query.DiscountApprovalId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DiscountApprovalMasterDto>(
            "dbo.usp_GetDiscountApprovalMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<DiscountApprovalSaveResultDto> CreateUpdateDiscountApprovalAsync(
        CreateUpdateDiscountApprovalMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DiscountApprovalId", request.DiscountApprovalId ?? 0, DbType.Int32);
        parameters.Add("@DiscountApprovalName", request.DiscountApprovalName, DbType.AnsiString, size: 100);
        // the SP takes the centers comma-separated
        parameters.Add("@CenterIds", string.Join(",", request.CenterIds ?? []), DbType.AnsiString, size: -1);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<DiscountApprovalSaveResultDto>(
            "dbo.usp_CreateUpdateDiscountApprovalMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
