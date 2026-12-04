using System.Data;
using Dapper;
using LisBackend.Data;
using LisBackend.Models.DTOs.DoctorMaster;
using LisBackend.Repositories.Interfaces;

namespace LisBackend.Repositories;

public class DoctorMasterRepository : IDoctorMasterRepository
{
    private readonly IDbConnectionFactory _db;

    public DoctorMasterRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<DoctorMasterDto>> GetDoctorMasterAsync(DoctorMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DoctorId", query.DoctorId, DbType.Int32);
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        // Query sends 1/0; the SP parameter is BIT.
        parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DoctorMasterDto>(
            "dbo.usp_GetDoctorMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<DoctorSaveResultDto> CreateUpdateDoctorAsync(
        CreateUpdateDoctorMasterDto request, string? passwordHash, string? modifiedBy)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@DoctorId", request.DoctorId ?? 0, DbType.Int32);
        parameters.Add("@CenterId", request.CenterId, DbType.Int32);
        parameters.Add("@TitleId", request.TitleId, DbType.Int32);
        parameters.Add("@DoctorName", request.DoctorName, DbType.AnsiString, size: 100);
        parameters.Add("@Gender", request.Gender, DbType.AnsiString, size: 10);
        parameters.Add("@Dob", request.Dob?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@Contact", request.Contact, DbType.AnsiString, size: 10);
        parameters.Add("@Email", request.Email, DbType.AnsiString, size: 150);
        parameters.Add("@Address", request.Address, DbType.AnsiString, size: 250);
        parameters.Add("@SpecializationId", request.SpecializationId, DbType.Int32);
        parameters.Add("@DepartmentId", request.DepartmentId, DbType.Int32);
        // Body sends 1/0; the SP parameters are BIT.
        parameters.Add("@CanApproveLabReport", request.CanApproveLabReport == 1, DbType.Boolean);
        parameters.Add("@IsActive", request.IsActive == 1, DbType.Boolean);
        parameters.Add("@SendReportCopyVia", request.SendReportCopyVia, DbType.AnsiString, size: 500);
        parameters.Add("@DoctorPhoto", request.DoctorPhoto, DbType.AnsiString, size: -1);
        parameters.Add("@DoctorSignature", request.DoctorSignature, DbType.AnsiString, size: -1);
        parameters.Add("@ActiveInCenters", request.ActiveInCenters, DbType.AnsiString, size: 1000);
        parameters.Add("@IsCreateLogin", request.IsCreateLogin == 1, DbType.Boolean);
        parameters.Add("@UserName", request.UserName, DbType.AnsiString, size: 50);
        parameters.Add("@PasswordHash", passwordHash, DbType.AnsiString, size: 255);
        parameters.Add("@ModifiedBy", modifiedBy, DbType.AnsiString, size: 50);

        using var connection = _db.CreateConnection();
        return await connection.QuerySingleAsync<DoctorSaveResultDto>(
            "dbo.usp_CreateUpdateDoctorMaster", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DoctorMasterDto>> SearchDoctorsAsync(SearchDoctorMasterQueryDto query)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@CenterId", query.CenterId, DbType.Int32);
        parameters.Add("@FromDate", SqlSearch.Date(query.FromDate), DbType.Date);
        parameters.Add("@ToDate", SqlSearch.Date(query.ToDate), DbType.Date);
        parameters.Add("@DoctorName", SqlSearch.Like(query.DoctorName), DbType.AnsiString, size: 100);
        parameters.Add("@Contact", SqlSearch.Like(query.Contact), DbType.AnsiString, size: 10);
        parameters.Add("@Email", SqlSearch.Like(query.Email), DbType.AnsiString, size: 150);
        parameters.Add("@Gender", string.IsNullOrWhiteSpace(query.Gender) ? null : query.Gender.Trim(), DbType.AnsiString, size: 10);
        parameters.Add("@SpecializationId", query.SpecializationId, DbType.Int32);
        parameters.Add("@DepartmentId", query.DepartmentId, DbType.Int32);
        parameters.Add("@IsActive", SqlSearch.Bit(query.IsActive), DbType.Boolean);

        using var connection = _db.CreateConnection();
        return await connection.QueryAsync<DoctorMasterDto>(
            "dbo.usp_SearchDoctorMaster", parameters, commandType: CommandType.StoredProcedure);
    }
}
