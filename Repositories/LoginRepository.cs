using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.Login;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class LoginRepository : ILoginRepository
{
    private readonly IDbConnectionFactory _db;

    public LoginRepository(IDbConnectionFactory db) => _db = db;

    public async Task<LoginUserRecord?> GetUserForLoginAsync(string userName)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserName", userName, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<LoginUserRecord>(
            "dbo.usp_GetUserForLogin", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<LoginBranchDto>> GetUserLoginBranchesAsync(int userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<LoginBranchDto>(
            "dbo.usp_GetUserLoginBranches", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<CreateLoginOtpResult> CreateLoginOtpAsync(
        int userId, int centerId, string contact, string otpHash, int expiresInSeconds, int resendAfterSeconds)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@Contact", contact, DbType.AnsiString, size: 10);
        parameters.Add("@OtpHash", otpHash, DbType.AnsiString, size: 100);
        parameters.Add("@ExpiresInSeconds", expiresInSeconds, DbType.Int32);
        parameters.Add("@ResendAfterSeconds", resendAfterSeconds, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CreateLoginOtpResult>(
            "dbo.usp_CreateLoginOtp", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<OtpVerifyStatus> VerifyLoginOtpAsync(int userId, int centerId, string otpHash, int maxAttempts)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@OtpHash", otpHash, DbType.AnsiString, size: 100);
        parameters.Add("@MaxAttempts", maxAttempts, DbType.Int32);

        using var connection = _db.CreateConnection();
        var result = await connection.ExecuteScalarAsync<int>(
            "dbo.usp_VerifyLoginOtp", parameters, commandType: CommandType.StoredProcedure);
        return (OtpVerifyStatus)result;
    }

    public async Task<IEnumerable<ActiveLoginSessionDto>> GetActiveLoginSessionsAsync(int userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<ActiveLoginSessionDto>(
            "dbo.usp_GetActiveLoginSessions", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ForceLogoutUserSessionsAsync(int userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(
            "dbo.usp_ForceLogoutUserSessions", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<CreateLoginSessionResult> CreateLoginSessionAsync(CreateLoginSessionCommand command)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", command.UserId, DbType.Int32);
        parameters.Add("@CenterId", command.CenterId, DbType.Int32);
        parameters.Add("@IsMultiLogin", command.IsMultiLogin, DbType.Boolean);
        parameters.Add("@ForceLogout", command.ForceLogout, DbType.Boolean);
        parameters.Add("@RefreshTokenHash", command.RefreshTokenHash, DbType.AnsiString, size: 100);
        parameters.Add("@RefreshTokenDays", command.RefreshTokenDays, DbType.Int32);
        parameters.Add("@Latitude", command.Latitude, DbType.Decimal, precision: 9, scale: 6);
        parameters.Add("@Longitude", command.Longitude, DbType.Decimal, precision: 9, scale: 6);
        parameters.Add("@Location", command.Location, DbType.String, size: 500);
        parameters.Add("@IpAddress", command.IpAddress, DbType.AnsiString, size: 45);
        parameters.Add("@UserAgent", command.UserAgent, DbType.String, size: 500);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CreateLoginSessionResult>(
            "dbo.usp_CreateLoginSession", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<RefreshLoginSessionResult> RefreshLoginSessionAsync(
        Guid sessionId, string refreshTokenHash, string newRefreshTokenHash, int refreshTokenDays)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SessionId", sessionId, DbType.Guid);
        parameters.Add("@RefreshTokenHash", refreshTokenHash, DbType.AnsiString, size: 100);
        parameters.Add("@NewRefreshTokenHash", newRefreshTokenHash, DbType.AnsiString, size: 100);
        parameters.Add("@RefreshTokenDays", refreshTokenDays, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<RefreshLoginSessionResult>(
            "dbo.usp_RefreshLoginSession", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> LogoutLoginSessionAsync(Guid sessionId, int userId, string logoutType)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SessionId", sessionId, DbType.Guid);
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@LogoutType", logoutType, DbType.AnsiString, size: 20);

        using var connection = _db.CreateConnection();
        var rows = await connection.ExecuteScalarAsync<int>(
            "dbo.usp_LogoutLoginSession", parameters, commandType: CommandType.StoredProcedure);
        return rows > 0;
    }

    public async Task<bool> IsLoginSessionActiveAsync(Guid sessionId, int userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SessionId", sessionId, DbType.Guid);
        parameters.Add("@UserId", userId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(
            "dbo.usp_IsLoginSessionActive", parameters, commandType: CommandType.StoredProcedure) == 1;
    }
}
