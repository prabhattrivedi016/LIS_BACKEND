using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.RoleMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class RoleMasterRepository : IRoleMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public RoleMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<RoleMasterDto>> GetRoleMasterAsync(RoleMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@RoleId", query.RoleId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<RoleMasterDto>(
            "dbo.usp_GetRoleMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<RoleSaveResultDto> CreateUpdateRoleAsync(CreateUpdateRoleMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@RoleId", request.RoleId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@RoleName", request.RoleName, DbType.AnsiString, size: 50);
        parameters.Add("@MappingCenters", request.MappingCenters, DbType.AnsiString, size: 1000);
        parameters.Add("@FaIconId", request.FaIconId, DbType.Int32);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<RoleSaveResultDto>(
            "dbo.usp_CreateUpdateRoleMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<FaIconMasterDto>> GetFaIconMasterAsync(FaIconMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<FaIconMasterDto>(
            "dbo.usp_GetFaIconMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<UserRoleDto>> GetUserRolesAsync(int userId, int centerId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@CenterId", centerId, DbType.Int32);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<UserRoleDto>(
            "dbo.usp_GetUserRoles",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RoleMasterDto>> SearchRolesAsync(SearchRoleMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FromDate", SqlSearch.Date(query.FromDate), DbType.Date);
        parameters.Add("@ToDate", SqlSearch.Date(query.ToDate), DbType.Date);
        parameters.Add("@RoleName", SqlSearch.Like(query.RoleName), DbType.AnsiString, size: 50);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@IsActive", SqlSearch.Bit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<RoleMasterDto>(
            "dbo.usp_SearchRoleMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
