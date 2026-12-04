using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.UserGroupMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class UserGroupMasterRepository : IUserGroupMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public UserGroupMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<UserGroupMasterDto>> GetUserGroupMasterAsync(UserGroupMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@GroupId", query.GroupId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<UserGroupMasterDto>(
            "dbo.usp_GetUserGroupMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<UserGroupSaveResultDto> CreateUpdateUserGroupAsync(CreateUpdateUserGroupDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@GroupId", request.GroupId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@GroupName", request.GroupName, DbType.AnsiString, size: 50);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<UserGroupSaveResultDto>(
            "dbo.usp_CreateUpdateUserGroupMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<UserGroupMappingResultDto> SaveUserGroupMappingAsync(SaveUserGroupMappingDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@GroupId", request.GroupId, DbType.Int32);
        parameters.Add("@UserIds", request.UserIds, DbType.AnsiString, size: -1);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<UserGroupMappingResultDto>(
            "dbo.usp_SaveUserGroupMapping", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<UserGroupMasterDto>> SearchUserGroupsAsync(SearchUserGroupMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@FromDate", SqlSearch.Date(query.FromDate), DbType.Date);
        parameters.Add("@ToDate", SqlSearch.Date(query.ToDate), DbType.Date);
        parameters.Add("@GroupName", SqlSearch.Like(query.GroupName), DbType.AnsiString, size: 50);
        parameters.Add("@UserId", query.UserId, DbType.Int32);
        parameters.Add("@IsActive", SqlSearch.Bit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<UserGroupMasterDto>(
            "dbo.usp_SearchUserGroupMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
