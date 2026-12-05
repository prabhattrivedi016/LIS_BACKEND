using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.Login;
using LisBackend.Models.DTOs.Otp;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class OtpRepository : IOtpRepository
{
    private readonly IDbConnectionFactory _db;

    public OtpRepository(IDbConnectionFactory db) => _db = db;

    public async Task<CreateMobileOtpResult> CreateMobileOtpAsync(string mobile, string purpose, string otpHash,
        int expiresInSeconds, int resendAfterSeconds, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Mobile", mobile, DbType.AnsiString, size: 10);
        parameters.Add("@Purpose", purpose, DbType.AnsiString, size: 30);
        parameters.Add("@OtpHash", otpHash, DbType.AnsiString, size: 100);
        parameters.Add("@ExpiresInSeconds", expiresInSeconds, DbType.Int32);
        parameters.Add("@ResendAfterSeconds", resendAfterSeconds, DbType.Int32);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CreateMobileOtpResult>(
            "dbo.usp_CreateMobileOtp", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<OtpVerifyStatus> VerifyMobileOtpAsync(string mobile, string purpose, string otpHash,
        int maxAttempts, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Mobile", mobile, DbType.AnsiString, size: 10);
        parameters.Add("@Purpose", purpose, DbType.AnsiString, size: 30);
        parameters.Add("@OtpHash", otpHash, DbType.AnsiString, size: 100);
        parameters.Add("@MaxAttempts", maxAttempts, DbType.Int32);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return (OtpVerifyStatus)await connection.ExecuteScalarAsync<int>(
            "dbo.usp_VerifyMobileOtp", parameters, commandType: CommandType.StoredProcedure);
    }
}
