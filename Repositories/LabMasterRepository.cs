using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.LabMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class LabMasterRepository : ILabMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public LabMasterRepository(IDbConnectionFactory db) => _db = db;

    // Query / body send 1/0; the SP parameters are BIT.
    private static bool? ToBit(int? value) => value.HasValue ? value == 1 : null;

    private async Task<IEnumerable<T>> ListAsync<T>(string procedure, DynamicParameters parameters)
    {
        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
    }

    // the save SPs return (Result, <the saved id>)
    private async Task<LabSaveResultDto> SaveAsync(string procedure, DynamicParameters parameters)
    {
        using var connection = _db.CreateConnection();
        var (result, id) = await connection.QuerySingleAsync<(int, int)>(
            procedure, parameters, commandType: CommandType.StoredProcedure);
        return new LabSaveResultDto { Result = (LabSaveStatus)result, Id = id };
    }

    public Task<IEnumerable<SampleContainerColorDto>> GetContainerColorsAsync(LabMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<SampleContainerColorDto>("dbo.usp_GetSampleContainerColorMaster", parameters);
    }

    public Task<IEnumerable<SampleTypeDto>> GetSampleTypesAsync(LabMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SampleTypeId", query.Id, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<SampleTypeDto>("dbo.usp_GetSampleTypeMaster", parameters);
    }

    public Task<LabSaveResultDto> CreateUpdateSampleTypeAsync(CreateUpdateSampleTypeDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@SampleTypeId", request.SampleTypeId ?? 0, DbType.Int32);
        parameters.Add("@SampleTypeName", request.SampleTypeName, DbType.AnsiString, size: 100);
        parameters.Add("@ContainerColorId", request.ContainerColorId, DbType.Int32);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateSampleTypeMaster", parameters);
    }

    public Task<IEnumerable<LabOptionDto>> GetOptionsAsync(LabOptionQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@OptionId", query.Id, DbType.Int32);
        parameters.Add("@OptionType", query.OptionType, DbType.AnsiString, size: 20);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<LabOptionDto>("dbo.usp_GetLabOptionMaster", parameters);
    }

    public Task<LabSaveResultDto> CreateUpdateOptionAsync(CreateUpdateLabOptionDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@OptionId", request.OptionId ?? 0, DbType.Int32);
        parameters.Add("@OptionType", request.OptionType, DbType.AnsiString, size: 20);
        parameters.Add("@OptionName", request.OptionName, DbType.AnsiString, size: 200);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateLabOptionMaster", parameters);
    }

    public Task<IEnumerable<InvestigationDto>> GetInvestigationsAsync(InvestigationQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        parameters.Add("@DepartmentId", query.DepartmentId, DbType.Int32);
        return ListAsync<InvestigationDto>("dbo.usp_GetInvestigationMaster", parameters);
    }

    public Task<IEnumerable<InvestigationCommentDto>> GetInvestigationCommentsAsync(InvestigationCommentQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CommentId", query.Id, DbType.Int32);
        parameters.Add("@InvestigationId", query.InvestigationId, DbType.Int32);
        parameters.Add("@IsActive", ToBit(query.IsActive), DbType.Boolean);
        return ListAsync<InvestigationCommentDto>("dbo.usp_GetInvestigationCommentMaster", parameters);
    }

    public Task<LabSaveResultDto> CreateUpdateInvestigationCommentAsync(
        CreateUpdateInvestigationCommentDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CommentId", request.CommentId ?? 0, DbType.Int32);
        parameters.Add("@InvestigationId", request.InvestigationId, DbType.Int32);
        parameters.Add("@CommentName", request.CommentName, DbType.AnsiString, size: 100);
        parameters.Add("@CommentValue", request.CommentValue, DbType.AnsiString, size: 500);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);
        return SaveAsync("dbo.usp_CreateUpdateInvestigationCommentMaster", parameters);
    }
}
