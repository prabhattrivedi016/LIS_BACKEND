using LisBackend.Exceptions;
using LisBackend.Models.DTOs.DiscountApprovalMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class DiscountApprovalMasterService : IDiscountApprovalMasterService
{
    private readonly IDiscountApprovalMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public DiscountApprovalMasterService(
        IDiscountApprovalMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<DiscountApprovalMasterDto>> GetDiscountApprovalMasterAsync(
        DiscountApprovalMasterQueryDto query) =>
        _repository.GetDiscountApprovalMasterAsync(query);

    public async Task<DiscountApprovalSaveResultDto> CreateUpdateDiscountApprovalAsync(
        CreateUpdateDiscountApprovalMasterDto request)
    {
        request.DiscountApprovalName = request.DiscountApprovalName?.Trim();
        request.CenterIds = request.CenterIds?.Distinct().ToList();

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateDiscountApprovalAsync(request, _currentUser.UserName);

        if (result.Result == DiscountApprovalSaveStatus.DuplicateName)
            throw new ConflictException($"Discount approval '{request.DiscountApprovalName}' already exists.");

        return result;
    }
}
