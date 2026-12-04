using LisBackend.Models.DTOs.DiscountApprovalMaster;

namespace LisBackend.Services.Interfaces;

public interface IDiscountApprovalMasterService
{
    Task<IEnumerable<DiscountApprovalMasterDto>> GetDiscountApprovalMasterAsync(DiscountApprovalMasterQueryDto query);

    /// <summary>
    /// Creates (discountApprovalId = 0) or updates a discount approval and its center mapping.
    /// Throws ConflictException when the name is already used by another discount approval.
    /// </summary>
    Task<DiscountApprovalSaveResultDto> CreateUpdateDiscountApprovalAsync(CreateUpdateDiscountApprovalMasterDto request);
}
