using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.CenterMaster;
using LisBackend.Models.Entities;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class CenterMasterRepository : ICenterMasterRepository
{
    private const string SelectColumns = @"
        centerId, centerName, centerCode, email, contact, centerType,
        activeInBranches, address, pincode, isActive";

    private readonly IDbConnectionFactory _db;

    public CenterMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<CenterDetailsDto>> GetCenterDetailsAsync(CenterDetailsQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);
        parameters.Add("@IsHomeCenter", query.IsHomeCenter.HasValue ? query.IsHomeCenter == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<CenterDetailsDto>(
            "dbo.usp_GetCenterDetails",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CenterDetailsDto>> SearchCenterMasterAsync(SearchCenterMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FromDate", query.FromDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@ToDate", query.ToDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@CenterName", LikeValue(query.CenterName), DbType.AnsiString, size: 250);
        parameters.Add("@CenterCode", LikeValue(query.CenterCode), DbType.AnsiString, size: 10);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);
        parameters.Add("@Address", LikeValue(query.Address), DbType.AnsiString, size: 250);
        parameters.Add("@Pincode", LikeValue(query.Pincode), DbType.AnsiString, size: 10);
        parameters.Add("@CenterType", query.CenterType, DbType.Int32);
        parameters.Add("@Email", LikeValue(query.Email), DbType.AnsiString, size: 200);
        parameters.Add("@Contact", LikeValue(query.Contact), DbType.AnsiString, size: 15);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<CenterDetailsDto>(
            "dbo.usp_SearchCenterMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    /// <summary>
    /// Prepares a "contains" search value: blank = no filter (null), and LIKE wildcards
    /// typed by the user (%, _, [) are escaped so they match literally.
    /// </summary>
    private static string? LikeValue(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

    public async Task<bool> UpdateCenterStatusAsync(int centerId, bool isActive, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", centerId, DbType.Int32);
        parameters.Add("@IsActive", isActive, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        var rowsAffected = await connection.ExecuteScalarAsync<int>(
            "dbo.usp_UpdateCenterStatus",
            parameters,
            commandType: CommandType.StoredProcedure);
        return rowsAffected > 0;
    }

    public async Task<CenterSaveResultDto> CreateUpdateCenterAsync(CreateUpdateCenterMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", request.CenterId ?? 0, DbType.Int32);
        parameters.Add("@CenterName", request.CenterName, DbType.AnsiString, size: 250);
        parameters.Add("@CenterCode", request.CenterCode, DbType.AnsiString, size: 10);
        parameters.Add("@Email", request.Email, DbType.AnsiString, size: 200);
        parameters.Add("@Contact", request.Contact, DbType.AnsiString, size: 15);
        parameters.Add("@CenterType", request.CenterType, DbType.Int32);
        parameters.Add("@HomeCenterId", request.HomeCenterId, DbType.Int32);
        parameters.Add("@ActiveInBranches", request.ActiveInBranches, DbType.AnsiString, size: 200);
        parameters.Add("@Address", request.Address, DbType.AnsiString, size: 250);
        parameters.Add("@Pincode", request.Pincode, DbType.AnsiString, size: 10);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<CenterSaveResultDto>(
            "dbo.usp_CreateUpdateCenterMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CenterMaster>> GetAllAsync()
    {
        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<CenterMaster>(
            $"SELECT {SelectColumns} FROM dbo.CenterMaster ORDER BY centerName");
    }

    public async Task<CenterMaster?> GetByIdAsync(int centerId)
    {
        using var connection = _db.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<CenterMaster>(
            $"SELECT {SelectColumns} FROM dbo.CenterMaster WHERE centerId = @centerId",
            new { centerId });
    }

    public async Task<bool> CodeExistsAsync(string centerCode, int? excludeCenterId = null)
    {
        using var connection = _db.CreateConnection();
        return await connection.ExecuteScalarAsync<bool>(@"
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.CenterMaster
                WHERE centerCode = @centerCode
                  AND (@excludeCenterId IS NULL OR centerId <> @excludeCenterId)
            ) THEN 1 ELSE 0 END",
            new { centerCode, excludeCenterId });
    }

    public async Task<int> CreateAsync(CenterMaster center)
    {
        using var connection = _db.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(@"
            INSERT INTO dbo.CenterMaster
                (centerName, centerCode, email, contact, centerType,
                 activeInBranches, address, pincode, isActive)
            VALUES
                (@CenterName, @CenterCode, @Email, @Contact, @CenterType,
                 @ActiveInBranches, @Address, @Pincode, @IsActive);
            SELECT CAST(SCOPE_IDENTITY() AS INT);", center);
    }

    public async Task<bool> UpdateAsync(CenterMaster center)
    {
        using var connection = _db.CreateConnection();
        var rows = await connection.ExecuteAsync(@"
            UPDATE dbo.CenterMaster SET
                centerName = @CenterName,
                centerCode = @CenterCode,
                email = @Email,
                contact = @Contact,
                centerType = @CenterType,
                activeInBranches = @ActiveInBranches,
                address = @Address,
                pincode = @Pincode,
                isActive = @IsActive
            WHERE centerId = @CenterId", center);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int centerId)
    {
        using var connection = _db.CreateConnection();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM dbo.CenterMaster WHERE centerId = @centerId", new { centerId });
        return rows > 0;
    }
}
