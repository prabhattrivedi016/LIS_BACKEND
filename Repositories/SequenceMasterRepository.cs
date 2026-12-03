using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.SequenceMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class SequenceMasterRepository : ISequenceMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public SequenceMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<SequenceMasterDto>> GetSequenceMasterAsync(SequenceMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SequenceId", query.SequenceId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<SequenceMasterDto>(
            "dbo.usp_GetSequenceMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<SequenceSaveResultDto> CreateUpdateSequenceAsync(
        CreateUpdateSequenceMasterDto request, string? modifiedBy, string? ipAddress)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SequenceId", request.SequenceId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@Name", request.Name, DbType.AnsiString, size: 50);
        // Empty prefix / separator = none.
        parameters.Add("@Prefix", request.Prefix ?? "", DbType.AnsiString, size: 10);
        parameters.Add("@FirstSeparator", request.FirstSeparator ?? "", DbType.AnsiString, size: 1);
        parameters.Add("@FyFormatId", (byte)(request.FyFormatId ?? 0), DbType.Byte);
        parameters.Add("@FyFormat", request.FyFormat?.Trim() ?? "", DbType.AnsiString, size: 10);
        parameters.Add("@SecondSeparator", request.SecondSeparator ?? "", DbType.AnsiString, size: 1);
        parameters.Add("@Length", (byte)request.Length!.Value, DbType.Byte);
        parameters.Add("@Preview", request.Preview, DbType.AnsiString, size: 50);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        parameters.Add("@IpAddress", ipAddress, DbType.AnsiString, size: 45);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<SequenceSaveResultDto>(
            "dbo.usp_CreateUpdateSequenceMaster",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
