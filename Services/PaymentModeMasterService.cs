using LisBackend.Exceptions;
using LisBackend.Models.DTOs.PaymentModeMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class PaymentModeMasterService : IPaymentModeMasterService
{
    private readonly IPaymentModeMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public PaymentModeMasterService(IPaymentModeMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<PaymentModeMasterDto>> GetPaymentModeMasterAsync(PaymentModeMasterQueryDto query) =>
        _repository.GetPaymentModeMasterAsync(query);

    public async Task<PaymentModeSaveResultDto> CreateUpdatePaymentModeAsync(CreateUpdatePaymentModeMasterDto request)
    {
        // Trim so " UPI " and "UPI" are treated as the same name.
        request.PaymentModeName = request.PaymentModeName?.Trim();

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdatePaymentModeAsync(request, _currentUser.UserName);

        if (result.Result == PaymentModeSaveStatus.DuplicateName)
            throw new ConflictException(
                $"Payment mode name '{request.PaymentModeName}' is already used by another payment mode of center {request.CenterId}.");

        return result;
    }
}
