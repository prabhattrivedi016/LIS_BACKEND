using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.UserAuthorization;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class UserAuthorizationRepository : IUserAuthorizationRepository
{
    private readonly IDbConnectionFactory _db;

    public UserAuthorizationRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<UserRightDto>> GetUserRightsAsync(UserRightMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<UserRightDto>(
            "dbo.usp_GetUserRightMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    private static DynamicParameters KeyParameters(UserAuthorizationKeyDto key)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Section", key.Section, DbType.AnsiString, size: 20);
        parameters.Add("@CenterId", key.CenterId, DbType.Int32);
        parameters.Add("@TypeId", (byte)(key.TypeId ?? 0), DbType.Byte);
        parameters.Add("@TargetId", key.TargetId, DbType.Int32);
        parameters.Add("@RoleId", key.RoleId ?? 0, DbType.Int32);
        return parameters;
    }

    public async Task<IEnumerable<int>> GetGrantsAsync(UserAuthorizationKeyDto key)
    {
        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<int>(
            "dbo.usp_GetUserAuthorization", KeyParameters(key), commandType: CommandType.StoredProcedure);
    }

    public async Task<UserAuthorizationSaveStatus> SaveGrantsAsync(SaveUserAuthorizationDto request, string? modifiedBy)
    {
        var parameters = KeyParameters(request);
        parameters.Add("@ItemIds", string.Join(",", request.ItemIds ?? []), DbType.AnsiString, size: -1);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return (UserAuthorizationSaveStatus)await connection.QuerySingleAsync<int>(
            "dbo.usp_SaveUserAuthorization", parameters, commandType: CommandType.StoredProcedure);
    }
}
