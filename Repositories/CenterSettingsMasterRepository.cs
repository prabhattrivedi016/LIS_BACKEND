using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.CenterSettingsMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class CenterSettingsMasterRepository : ICenterSettingsMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public CenterSettingsMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<CenterSettingsMasterDto>> GetCenterSettingsAsync(CenterSettingsMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterSettingId", query.CenterSettingId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<CenterSettingsMasterDto>(
            "dbo.usp_GetCenterSettingsMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<CenterSettingsSaveResultDto> CreateUpdateCenterSettingsAsync(
        CreateUpdateCenterSettingsMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@RateTypeId", request.RateTypeId, DbType.Int32);
        parameters.Add("@OwnerName", request.OwnerName, DbType.AnsiString, size: 100);
        parameters.Add("@PanNo", request.PanNo, DbType.AnsiString, size: 10);
        parameters.Add("@SalesExecutiveId", request.SalesExecutiveId, DbType.Int32);
        parameters.Add("@SettlementTypeId", request.SettlementTypeId, DbType.Int32);
        parameters.Add("@SecurityAmt", request.SecurityAmt ?? 0, DbType.Decimal, precision: 18, scale: 2);
        parameters.Add("@CreditLimit", request.CreditLimit ?? 0, DbType.Decimal, precision: 18, scale: 2);
        parameters.Add("@LowBalanceAlert", request.LowBalanceAlert ?? 0, DbType.Decimal, precision: 18, scale: 2);
        // VARCHAR(MAX): size -1
        parameters.Add("@DealDocument", request.DealDocument, DbType.AnsiString, size: -1);
        parameters.Add("@DealDocumentName", request.DealDocumentName, DbType.AnsiString, size: 255);
        parameters.Add("@UhidSequenceId", request.UhidSequenceId, DbType.Int32);
        parameters.Add("@BillSequenceId", request.BillSequenceId, DbType.Int32);
        parameters.Add("@ReceiptSequenceId", request.ReceiptSequenceId, DbType.Int32);
        // Body sends 1/0; the SP parameters are BIT.
        parameters.Add("@IsPanVerified", request.IsPanVerified == 1, DbType.Boolean);
        parameters.Add("@IsPrePrintedBarcode", request.IsPrePrintedBarcode == 1, DbType.Boolean);
        parameters.Add("@IsDueReport", request.IsDueReport == 1, DbType.Boolean);
        parameters.Add("@IsReportLock", request.IsReportLock == 1, DbType.Boolean);
        parameters.Add("@IsBookingLock", request.IsBookingLock == 1, DbType.Boolean);
        parameters.Add("@IsSmsAllow", request.IsSmsAllow == 1, DbType.Boolean);
        parameters.Add("@IsEmailAllow", request.IsEmailAllow == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CenterSettingsSaveResultDto>(
            "dbo.usp_CreateUpdateCenterSettingsMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
