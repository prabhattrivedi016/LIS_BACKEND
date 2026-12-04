using LisBackend.Models.DTOs.DepartmentMaster;

namespace LisBackend.Services.Interfaces;

public interface IDepartmentMasterService
{
    Task<IEnumerable<DepartmentMasterDto>> GetDepartmentsAsync(DepartmentMasterQueryDto query);

    /// <summary>
    /// Creates (departmentId = 0) or updates a department. Throws ConflictException when the name or
    /// code is already used by another department.
    /// </summary>
    Task<DepartmentSaveResultDto> CreateUpdateDepartmentAsync(CreateUpdateDepartmentMasterDto request);

    Task<IEnumerable<DepartmentOptionDto>> GetOptionsAsync(DepartmentOptionQueryDto query);

    /// <summary>Creates (optionId = 0) or renames an option. Throws ConflictException for a duplicate name of the type.</summary>
    Task<DepartmentOptionSaveResultDto> CreateUpdateOptionAsync(CreateUpdateDepartmentOptionDto request);

    /// <summary>Search (HTTP QUERY); every filter is optional.</summary>
    Task<IEnumerable<DepartmentMasterDto>> SearchDepartmentsAsync(SearchDepartmentMasterQueryDto query);
}
