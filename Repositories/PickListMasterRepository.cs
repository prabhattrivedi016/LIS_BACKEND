using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.PickListMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class PickListMasterRepository : IPickListMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public PickListMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<PickListMasterDto>> GetPickListMasterAsync(string name)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@name", name, DbType.String, size: 100); // SP parameter is NVARCHAR(100)

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<PickListMasterDto>(
            "dbo.usp_GetPickListMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
