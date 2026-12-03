using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.ProMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class ProMasterRepository : IProMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public ProMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ProMasterDto>> GetProMasterAsync(ProMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ProId", query.ProId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<ProMasterDto>(
            "dbo.usp_GetProMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<ProSaveResultDto> CreateUpdateProAsync(CreateUpdateProMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ProId", request.ProId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@ProName", request.ProName, DbType.AnsiString, size: 100);
        parameters.Add("@Contact", request.Contact, DbType.AnsiString, size: 10);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<ProSaveResultDto>(
            "dbo.usp_CreateUpdateProMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
