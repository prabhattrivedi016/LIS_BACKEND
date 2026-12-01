using LisBackend.Models.DTOs.PaymentModeMaster;

namespace LisBackend.Services.Interfaces;

public interface IPaymentModeMasterService
{
    Task<IEnumerable<PaymentModeMasterDto>> GetPaymentModeMasterAsync(PaymentModeMasterQueryDto query);

    /// <summary>
    /// Creates (paymentModeId = 0) or updates a payment mode. Throws ConflictException when the
    /// name is already used by another payment mode of the same center.
    /// </summary>
    Task<PaymentModeSaveResultDto> CreateUpdatePaymentModeAsync(CreateUpdatePaymentModeMasterDto request);
}
