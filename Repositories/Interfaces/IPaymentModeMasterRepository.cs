using LisBackend.Models.DTOs.PaymentModeMaster;

namespace LisBackend.Repositories.Interfaces;

public interface IPaymentModeMasterRepository
{
    /// <summary>Runs dbo.usp_GetPaymentModeMaster. Null filters mean "all".</summary>
    Task<IEnumerable<PaymentModeMasterDto>> GetPaymentModeMasterAsync(PaymentModeMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdatePaymentModeMaster. PaymentModeId 0 = create, otherwise update.</summary>
    Task<PaymentModeSaveResultDto> CreateUpdatePaymentModeAsync(CreateUpdatePaymentModeMasterDto request, string? modifiedBy);
}
