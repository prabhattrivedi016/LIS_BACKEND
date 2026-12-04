using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.Navigation;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class NavigationRepository : INavigationRepository
{
    private readonly IDbConnectionFactory _db;

    public NavigationRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameters are BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    private static string Csv(IEnumerable<int> ids) => string.Join(",", ids);

    private async Task<T> SingleAsync<T>(string procedure, DynamicParameters parameters)
    {
        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
    }

    private async Task<IEnumerable<T>> ListAsync<T>(string procedure, DynamicParameters parameters)
    {
        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public Task<IEnumerable<FaIconListDto>> GetFaIconListAsync(FaIconListQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<FaIconListDto>("dbo.usp_GetFaIconList", parameters);
    }

    public Task<IEnumerable<NavigationTabDto>> GetTabsAsync(NavigationTabQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@TabId", query.TabId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<NavigationTabDto>("dbo.usp_GetNavigationTabMaster", parameters);
    }

    public Task<NavigationTabSaveResultDto> CreateUpdateTabAsync(
        CreateUpdateNavigationTabDto request, string? modifiedBy, string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@TabId", request.TabId ?? 0, DbType.Int32);
        parameters.Add("@TabName", request.TabName, DbType.AnsiString, size: 30);
        parameters.Add("@FaIconId", request.FaIconId, DbType.Int32);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);
        return SingleAsync<NavigationTabSaveResultDto>("dbo.usp_CreateUpdateNavigationTabMaster", parameters);
    }

    public Task<IEnumerable<NavigationSubMenuDto>> GetSubMenusAsync(NavigationSubMenuQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SubMenuId", query.SubMenuId, DbType.Int32);
        parameters.Add("@TabId", query.TabId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<NavigationSubMenuDto>("dbo.usp_GetNavigationSubMenuMaster", parameters);
    }

    public Task<NavigationSubMenuSaveResultDto> CreateUpdateSubMenuAsync(
        CreateUpdateNavigationSubMenuDto request, string? modifiedBy, string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SubMenuId", request.SubMenuId ?? 0, DbType.Int32);
        parameters.Add("@TabId", request.TabId, DbType.Int32);
        parameters.Add("@SubMenuName", request.SubMenuName, DbType.AnsiString, size: 50);
        parameters.Add("@Url", request.Url, DbType.AnsiString, size: 100);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);
        return SingleAsync<NavigationSubMenuSaveResultDto>("dbo.usp_CreateUpdateNavigationSubMenuMaster", parameters);
    }

    public async Task<NavigationSequenceSaveStatus> UpdateTabSequenceAsync(IEnumerable<int> tabIds, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@TabIds", Csv(tabIds), DbType.AnsiString, size: -1);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return (NavigationSequenceSaveStatus)await SingleAsync<int>("dbo.usp_UpdateNavigationTabSequenceNo", parameters);
    }

    public async Task<NavigationSequenceSaveStatus> UpdateSubMenuSequenceAsync(
        int tabId, IEnumerable<int> subMenuIds, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@TabId", tabId, DbType.Int32);
        parameters.Add("@SubMenuIds", Csv(subMenuIds), DbType.AnsiString, size: -1);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return (NavigationSequenceSaveStatus)await SingleAsync<int>("dbo.usp_UpdateNavigationSubMenuSequenceNo", parameters);
    }

    public Task<IEnumerable<int>> GetRoleMenuMappingAsync(int centerId, int roleId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@RoleId", roleId, DbType.Int32);
        return ListAsync<int>("dbo.usp_GetRoleWiseMenuMapping", parameters);
    }

    public async Task<RoleMenuMappingSaveStatus> SaveRoleMenuMappingAsync(
        int centerId, int roleId, IEnumerable<int> subMenuIds, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@RoleId", roleId, DbType.Int32);
        parameters.Add("@SubMenuIds", Csv(subMenuIds), DbType.AnsiString, size: -1);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return (RoleMenuMappingSaveStatus)await SingleAsync<int>("dbo.usp_SaveRoleWiseMenuMapping", parameters);
    }

    public async Task<UserNavigationDto> GetUserNavigationAsync(int userId, int centerId, int roleId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@RoleId", roleId, DbType.Int32);

        using var connection = _db.CreateConnection();
        // three result sets: tabs, sub menus, Quick Links
        using var grid = await connection.QueryMultipleAsync(
            "dbo.usp_GetUserTabAndSubMenuMapping", parameters, commandType: CommandType.StoredProcedure);

        return new UserNavigationDto
        {
            Tabs = (await grid.ReadAsync<UserNavigationTabDto>()).ToList(),
            SubMenus = (await grid.ReadAsync<UserNavigationSubMenuDto>()).ToList(),
            FavoriteSubMenus = (await grid.ReadAsync<UserNavigationSubMenuDto>()).ToList()
        };
    }

    public async Task<FavoriteSubMenuSaveStatus> SaveFavoriteSubMenusAsync(
        int userId, int centerId, int roleId, IEnumerable<int> subMenuIds)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", userId, DbType.Int32);
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@RoleId", roleId, DbType.Int32);
        parameters.Add("@SubMenuIds", Csv(subMenuIds), DbType.AnsiString, size: 200);
        return (FavoriteSubMenuSaveStatus)await SingleAsync<int>("dbo.usp_SaveUserFavoriteSubMenu", parameters);
    }
}
