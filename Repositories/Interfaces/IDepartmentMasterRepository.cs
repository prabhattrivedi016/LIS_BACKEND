using LisBackend.Models.DTOs.DepartmentMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IDepartmentMasterRepository
{
    /// <summary>Runs dbo.usp_GetDepartmentMaster. Null filters mean "all".</summary>
    Task<IEnumerable<DepartmentMasterDto>> GetDepartmentsAsync(DepartmentMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateDepartmentMaster. DepartmentId 0 = create, otherwise update.</summary>
    Task<DepartmentSaveResultDto> CreateUpdateDepartmentAsync(CreateUpdateDepartmentMasterDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_GetDepartmentOptionMaster. Null filters mean "all".</summary>
    Task<IEnumerable<DepartmentOptionDto>> GetOptionsAsync(DepartmentOptionQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateDepartmentOptionMaster. OptionId 0 = create, otherwise rename.</summary>
    Task<DepartmentOptionSaveResultDto> CreateUpdateOptionAsync(CreateUpdateDepartmentOptionDto request, string? modifiedBy);

    /// <summary>Runs dbo.usp_SearchDepartmentMaster. Null filters mean "not applied".</summary>
    Task<IEnumerable<DepartmentMasterDto>> SearchDepartmentsAsync(SearchDepartmentMasterQueryDto query);
}
