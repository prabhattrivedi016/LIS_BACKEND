using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.PanelMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class PanelMasterRepository : IPanelMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public PanelMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<PanelMasterDto>> GetPanelMasterAsync(PanelMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PanelId", query.PanelId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<PanelMasterDto>(
            "dbo.usp_GetPanelMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<PanelSaveResultDto> CreateUpdatePanelAsync(CreateUpdatePanelMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PanelId", request.PanelId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@PanelName", request.PanelName, DbType.AnsiString, size: 100);
        parameters.Add("@PanelCode", request.PanelCode, DbType.AnsiString, size: 20);
        parameters.Add("@RateListId", request.RateListId, DbType.Int32);
        parameters.Add("@AllowedPaymentModes", request.AllowedPaymentModes, DbType.AnsiString, size: 500);
        parameters.Add("@ActiveInCenters", request.ActiveInCenters, DbType.AnsiString, size: 1000);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<PanelSaveResultDto>(
            "dbo.usp_CreateUpdatePanelMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
