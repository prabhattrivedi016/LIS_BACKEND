using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.SalesMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class SalesMasterRepository : ISalesMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public SalesMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<SalesMasterDto>> GetSalesMasterAsync(SalesMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SalesId", query.SalesId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<SalesMasterDto>(
            "dbo.usp_GetSalesMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<SalesSaveResultDto> CreateUpdateSalesAsync(
        CreateUpdateSalesMasterDto request, string? modifiedBy, string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SalesId", request.SalesId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@SalesCode", request.SalesCode, DbType.AnsiString, size: 20);
        parameters.Add("@SalesName", request.SalesName, DbType.AnsiString, size: 100);
        // Empty mobile / email = none.
        parameters.Add("@Mobile", request.Mobile ?? "", DbType.AnsiString, size: 10);
        parameters.Add("@Email", request.Email ?? "", DbType.AnsiString, size: 100);
        // Body sends 1/0; the SP parameters are BIT.
        parameters.Add("@IsMobileVerified", request.IsMobileVerified == 1, DbType.Boolean);
        parameters.Add("@IsEmailVerified", request.IsEmailVerified == 1, DbType.Boolean);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<SalesSaveResultDto>(
            "dbo.usp_CreateUpdateSalesMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
