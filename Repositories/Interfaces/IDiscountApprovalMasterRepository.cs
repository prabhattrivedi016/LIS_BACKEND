using LisBackend.Models.DTOs.DiscountApprovalMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IDiscountApprovalMasterRepository
{
    /// <summary>Runs dbo.usp_GetDiscountApprovalMaster. Null filters mean "all".</summary>
    Task<IEnumerable<DiscountApprovalMasterDto>> GetDiscountApprovalMasterAsync(DiscountApprovalMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateDiscountApprovalMaster. DiscountApprovalId 0 = create, otherwise update.</summary>
    Task<DiscountApprovalSaveResultDto> CreateUpdateDiscountApprovalAsync(
        CreateUpdateDiscountApprovalMasterDto request, string? modifiedBy);
}
