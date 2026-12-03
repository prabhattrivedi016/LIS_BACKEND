using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.CollectionAreaMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class CollectionAreaMasterRepository : ICollectionAreaMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public CollectionAreaMasterRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameters are BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    public async Task<IEnumerable<CollectionAreaDto>> GetAreasAsync(CollectionAreaQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@AreaId", query.AreaId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<CollectionAreaDto>(
            "dbo.usp_GetCollectionAreaMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<CollectionAreaSaveResultDto> CreateUpdateAreaAsync(
        CreateUpdateCollectionAreaDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@AreaId", request.AreaId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@Pincode", request.Pincode, DbType.AnsiStringFixedLength, size: 6);
        parameters.Add("@AreaName", request.AreaName, DbType.AnsiString, size: 100);
        parameters.Add("@SlotId", request.SlotId, DbType.Int32);
        parameters.Add("@MaxBookingsPerSlot", request.MaxBookingsPerSlot, DbType.Int32);
        parameters.Add("@HomeVisitCharge", request.HomeVisitCharge, DbType.Decimal, precision: 10, scale: 2);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CollectionAreaSaveResultDto>(
            "dbo.usp_CreateUpdateCollectionAreaMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CollectionSlotDto>> GetSlotsAsync(CollectionSlotQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SlotId", query.SlotId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<CollectionSlotDto>(
            "dbo.usp_GetCollectionSlotMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<CollectionSlotSaveResultDto> CreateUpdateSlotAsync(
        CreateUpdateCollectionSlotDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SlotId", request.SlotId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@StartTime", TimeSpan.Parse(request.StartTime!), DbType.Time);
        parameters.Add("@EndTime", TimeSpan.Parse(request.EndTime!), DbType.Time);
        parameters.Add("@IsActive", ToBit(request.IsActive) ?? true, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CollectionSlotSaveResultDto>(
            "dbo.usp_CreateUpdateCollectionSlotMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
