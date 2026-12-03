using LisBackend.Exceptions;
using LisBackend.Models.DTOs.SalesMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class SalesMasterService : ISalesMasterService
{
    private readonly ISalesMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public SalesMasterService(ISalesMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<SalesMasterDto>> GetSalesMasterAsync(SalesMasterQueryDto query) =>
        _repository.GetSalesMasterAsync(query);

    public async Task<SalesSaveResultDto> CreateUpdateSalesAsync(CreateUpdateSalesMasterDto request, string? ipAddress)
    {
        // Trim so " se001 " and "SE001" are treated as the same code.
        request.SalesCode = request.SalesCode?.Trim().ToUpperInvariant();
        request.SalesName = request.SalesName?.Trim();
        request.Mobile = request.Mobile?.Trim();
        request.Email = request.Email?.Trim().ToLowerInvariant();

        // createdBy (new) / modifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateSalesAsync(request, _currentUser.UserName, ipAddress);

        if (result.Result == SalesSaveStatus.DuplicateCode)
            throw new ConflictException(
                $"Sales code '{request.SalesCode}' is already used by another sales person of center {request.CenterId}.");

        return result;
    }
}
