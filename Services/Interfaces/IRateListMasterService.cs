using LisBackend.Models.DTOs.RateListMaster;

namespace LisBackend.Services.Interfaces;

public interface IRateListMasterService
{
    Task<IEnumerable<RateListMasterDto>> GetRateListMasterAsync(RateListMasterQueryDto query);

    /// <summary>
    /// Rate list dropdown: the active rate lists of the branch the user logged in to
    /// (access token centerId). Null when the token carries no centerId.
    /// </summary>
    Task<IEnumerable<RateListDropdownDto>?> GetActiveBranchRateListsAsync();

    /// <summary>
    /// Creates (rateListId = 0) or updates a rate list. Throws ConflictException when the
    /// name is already used by another rate list of the same center.
    /// </summary>
    Task<RateListSaveResultDto> CreateUpdateRateListAsync(CreateUpdateRateListMasterDto request);
}
