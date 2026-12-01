using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.PaymentModeMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class PaymentModeMasterRepository : IPaymentModeMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public PaymentModeMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<PaymentModeMasterDto>> GetPaymentModeMasterAsync(PaymentModeMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PaymentModeId", query.PaymentModeId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<PaymentModeMasterDto>(
            "dbo.usp_GetPaymentModeMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<PaymentModeSaveResultDto> CreateUpdatePaymentModeAsync(CreateUpdatePaymentModeMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@PaymentModeId", request.PaymentModeId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@PaymentModeName", request.PaymentModeName, DbType.AnsiString, size: 100);
        parameters.Add("@PaymentModeTypeId", request.PaymentModeTypeId, DbType.Int32);
        // Body sends 1/0; the SP parameters are BIT.
        parameters.Add("@IsRefundAllowed", request.IsRefundAllowed == 1, DbType.Boolean);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<PaymentModeSaveResultDto>(
            "dbo.usp_CreateUpdatePaymentModeMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
