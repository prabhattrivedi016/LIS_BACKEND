using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.ReferLabMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class ReferLabMasterRepository : IReferLabMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public ReferLabMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ReferLabMasterDto>> GetReferLabMasterAsync(ReferLabMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ReferLabId", query.ReferLabId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<ReferLabMasterDto>(
            "dbo.usp_GetReferLabMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<ReferLabSaveResultDto> CreateUpdateReferLabAsync(
        CreateUpdateReferLabMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ReferLabId", request.ReferLabId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@ReferLabName", request.ReferLabName, DbType.AnsiString, size: 150);
        parameters.Add("@ContactPerson", request.ContactPerson, DbType.AnsiString, size: 100);
        parameters.Add("@ContactNumber", request.ContactNumber, DbType.AnsiString, size: 10);
        parameters.Add("@Address", request.Address, DbType.AnsiString, size: 250);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<ReferLabSaveResultDto>(
            "dbo.usp_CreateUpdateReferLabMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
