using LisBackend.Models.DTOs.RateListMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IRateListMasterRepository
{
    /// <summary>Runs dbo.usp_GetRateListMaster. Null filters mean "all".</summary>
    Task<IEnumerable<RateListMasterDto>> GetRateListMasterAsync(RateListMasterQueryDto query);

    /// <summary>Runs dbo.usp_GetRateListDropdown: the active rate lists of one center.</summary>
    Task<IEnumerable<RateListDropdownDto>> GetRateListDropdownAsync(int centerId);

    /// <summary>Runs dbo.usp_CreateUpdateRateListMaster. RateListId 0 = create, otherwise update.</summary>
    Task<RateListSaveResultDto> CreateUpdateRateListAsync(CreateUpdateRateListMasterDto request, string? modifiedBy);
}
