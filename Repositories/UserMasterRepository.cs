using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.UserMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class UserMasterRepository : IUserMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public UserMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<UserMasterDto>> GetUserMasterAsync(UserMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", query.UserId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<UserMasterDto>(
            "dbo.usp_GetUserMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<UserMasterDto>> SearchUserMasterAsync(SearchUserMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FromDate", query.FromDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@ToDate", query.ToDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@Name", LikeValue(query.Name), DbType.String, size: 200);
        parameters.Add("@UserName", LikeValue(query.UserName), DbType.AnsiString, size: 50);
        parameters.Add("@Gender", string.IsNullOrWhiteSpace(query.Gender) ? null : query.Gender.Trim(), DbType.AnsiString, size: 10);
        parameters.Add("@Contact", LikeValue(query.Contact), DbType.AnsiString, size: 10);
        parameters.Add("@Email", LikeValue(query.Email), DbType.String, size: 300);
        parameters.Add("@Address", LikeValue(query.Address), DbType.String, size: 500);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);
        parameters.Add("@LoginType", query.LoginType, DbType.Int32);
        parameters.Add("@IsMultiLogin", query.IsMultiLogin.HasValue ? query.IsMultiLogin == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<UserMasterDto>(
            "dbo.usp_SearchUserMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> UpdateUserStatusAsync(int userId, bool isActive, string? modifiedBy, string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@IsActive", isActive, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);

        using var connection = _db.CreateConnection();
        var rowsAffected = await connection.ExecuteScalarAsync<int>(
            "dbo.usp_UpdateUserStatus",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rowsAffected > 0;
    }

    /// <summary>Blank = no filter. Escapes LIKE wildcards so the text is matched literally.</summary>
    private static string? LikeValue(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

    public async Task<UserSaveResultDto> CreateUpdateUserAsync(
        CreateUpdateUserMasterDto request,
        string? passwordHash,
        string? profilePasswordHash,
        string? modifiedBy,
        string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", request.UserId ?? 0, DbType.Int32);
        parameters.Add("@Name", request.Name, DbType.String, size: 100);
        parameters.Add("@Gender", request.Gender, DbType.AnsiString, size: 10);
        parameters.Add("@Dob", request.Dob?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@Contact", request.Contact, DbType.AnsiString, size: 10);
        parameters.Add("@Email", request.Email, DbType.String, size: 150);
        parameters.Add("@Address", request.Address, DbType.String, size: 250);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@UserName", request.UserName, DbType.AnsiString, size: 50);
        parameters.Add("@LoginType", request.LoginType, DbType.Int32);
        // 1/0 -> BIT; null = SP default (0 on create, keep on update).
        parameters.Add("@IsMultiLogin", request.IsMultiLogin.HasValue ? request.IsMultiLogin == 1 : null, DbType.Boolean);
        parameters.Add("@ActiveInCenters", request.ActiveInCenters, DbType.AnsiString, size: 200);
        parameters.Add("@PasswordHash", passwordHash, DbType.AnsiString, size: 255);
        parameters.Add("@ProfilePasswordHash", profilePasswordHash, DbType.AnsiString, size: 255);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<UserSaveResultDto>(
            "dbo.usp_CreateUpdateUserMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
