using System.Data;
using System.Text.Json;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.CenterConfiguration;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class CenterConfigurationRepository : ICenterConfigurationRepository
{
    private readonly IDbConnectionFactory _db;

    public CenterConfigurationRepository(IDbConnectionFactory db) => _db = db;

    public async Task<(CenterConfigurationDto? Configuration, List<WorkingHourDto> WorkingHours)> GetAsync(int centerId)
    {
        using var connection = _db.CreateConnection();
        using var grid = await connection.QueryMultipleAsync(
            "dbo.usp_GetCenterConfiguration", new { CenterId = centerId }, commandType: CommandType.StoredProcedure);
        var configuration = (await grid.ReadAsync<CenterConfigurationDto>()).FirstOrDefault();
        var hours = (await grid.ReadAsync<WorkingHourDto>()).ToList();
        return (configuration, hours);
    }

    public async Task<int> SaveAsync(CenterConfigurationDto r, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", r.CenterId, DbType.Int32);
        parameters.Add("@Gstin", string.IsNullOrWhiteSpace(r.Gstin) ? null : r.Gstin.Trim().ToUpperInvariant(), DbType.AnsiString, size: 15);
        parameters.Add("@MaxDiscountPercent", r.MaxDiscountPercent, DbType.Decimal, precision: 5, scale: 2);
        parameters.Add("@IsRoundOffBills", r.IsRoundOffBills == 1, DbType.Boolean);
        parameters.Add("@IsAllowBackDateBooking", r.IsAllowBackDateBooking == 1, DbType.Boolean);
        parameters.Add("@IsAllowHomeCollection", r.IsAllowHomeCollection == 1, DbType.Boolean);
        parameters.Add("@IsWhatsappAllow", r.IsWhatsappAllow == 1, DbType.Boolean);
        parameters.Add("@IsAutoSendReport", r.IsAutoSendReport == 1, DbType.Boolean);
        parameters.Add("@IsCriticalValueAlert", r.IsCriticalValueAlert == 1, DbType.Boolean);
        parameters.Add("@AlertMobile", string.IsNullOrWhiteSpace(r.AlertMobile) ? null : r.AlertMobile.Trim(), DbType.AnsiString, size: 10);
        parameters.Add("@IsPrintLetterhead", r.IsPrintLetterhead == 1, DbType.Boolean);
        parameters.Add("@IsPrintNablLogo", r.IsPrintNablLogo == 1, DbType.Boolean);
        parameters.Add("@IsPrintDoctorSignature", r.IsPrintDoctorSignature == 1, DbType.Boolean);
        parameters.Add("@IsPrintQrCode", r.IsPrintQrCode == 1, DbType.Boolean);
        parameters.Add("@ReportWatermark", string.IsNullOrWhiteSpace(r.ReportWatermark) ? null : r.ReportWatermark.Trim(), DbType.AnsiString, size: 40);
        parameters.Add("@ReportFooterNote", string.IsNullOrWhiteSpace(r.ReportFooterNote) ? null : r.ReportFooterNote.Trim(), DbType.AnsiString, size: 500);
        // the SP reads the days with OPENJSON (camelCase names)
        parameters.Add("@WorkingHoursJson", JsonSerializer.Serialize(r.WorkingHours.Select(w => new
        {
            dayOfWeek = w.DayOfWeek,
            isOpen = w.IsOpen,
            openTime = w.OpenTime,
            closeTime = w.CloseTime
        })), DbType.String, size: -1);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<int>(
            "dbo.usp_SaveCenterConfiguration", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> SaveUserMappingAsync(int centerId, IEnumerable<int> userIds, string? modifiedBy)
    {
        using var connection = _db.CreateConnection();
        var row = await connection.QuerySingleAsync<(int Result, int MappedCount)>(
            "dbo.usp_SaveCenterUserMapping",
            new
            {
                CenterId = centerId,
                UserIds = new DbString { Value = string.Join(",", userIds), IsAnsi = true, Length = -1 },
                ModifiedBy = modifiedBy
            },
            commandType: CommandType.StoredProcedure);
        return row.Result;
    }
}
