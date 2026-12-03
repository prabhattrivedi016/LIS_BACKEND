using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.RateListMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class RateListMasterRepository : IRateListMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public RateListMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<RateListMasterDto>> GetRateListMasterAsync(RateListMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@RateListId", query.RateListId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<RateListMasterDto>(
            "dbo.usp_GetRateListMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RateListDropdownDto>> GetRateListDropdownAsync(int centerId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", centerId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<RateListDropdownDto>(
            "dbo.usp_GetRateListDropdown",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<RateListSaveResultDto> CreateUpdateRateListAsync(CreateUpdateRateListMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@RateListId", request.RateListId ?? 0, DbType.Int32);
        parameters.Add("@RateListName", request.RateListName, DbType.AnsiString, size: 100);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<RateListSaveResultDto>(
            "dbo.usp_CreateUpdateRateListMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
