using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.ReferDoctorMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class ReferDoctorMasterRepository : IReferDoctorMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public ReferDoctorMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ReferDoctorMasterDto>> GetReferDoctorMasterAsync(ReferDoctorMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ReferDoctorId", query.ReferDoctorId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<ReferDoctorMasterDto>(
            "dbo.usp_GetReferDoctorMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<ReferDoctorSaveResultDto> CreateUpdateReferDoctorAsync(
        CreateUpdateReferDoctorMasterDto request, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@ReferDoctorId", request.ReferDoctorId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@TitleId", request.TitleId, DbType.Int32);
        parameters.Add("@DoctorName", request.DoctorName, DbType.AnsiString, size: 100);
        parameters.Add("@Contact", request.Contact, DbType.AnsiString, size: 10);
        parameters.Add("@ClinicName", request.ClinicName, DbType.AnsiString, size: 150);
        parameters.Add("@Address", request.Address, DbType.AnsiString, size: 250);
        parameters.Add("@ProId", request.ProId, DbType.Int32);
        // Body sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<ReferDoctorSaveResultDto>(
            "dbo.usp_CreateUpdateReferDoctorMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ReferDoctorMasterDto>> SearchReferDoctorsAsync(SearchReferDoctorMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@FromDate", SqlSearch.Date(query.FromDate), DbType.Date);
        parameters.Add("@ToDate", SqlSearch.Date(query.ToDate), DbType.Date);
        parameters.Add("@DoctorName", SqlSearch.Like(query.DoctorName), DbType.AnsiString, size: 100);
        parameters.Add("@Contact", SqlSearch.Like(query.Contact), DbType.AnsiString, size: 10);
        parameters.Add("@ClinicName", SqlSearch.Like(query.ClinicName), DbType.AnsiString, size: 150);
        parameters.Add("@ProId", query.ProId, DbType.Int32);
        parameters.Add("@IsActive", SqlSearch.Bit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<ReferDoctorMasterDto>(
            "dbo.usp_SearchReferDoctorMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
