using LisBackend.Exceptions;
using LisBackend.Models.DTOs.PanelMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class PanelMasterService : IPanelMasterService
{
    private readonly IPanelMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public PanelMasterService(IPanelMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<PanelMasterDto>> GetPanelMasterAsync(PanelMasterQueryDto query) =>
        _repository.GetPanelMasterAsync(query);

    public async Task<PanelSaveResultDto> CreateUpdatePanelAsync(CreateUpdatePanelMasterDto request)
    {
        // Trim so " Cash " and "Cash" are the same name; codes are stored in upper case.
        request.PanelName = request.PanelName?.Trim();
        request.PanelCode = request.PanelCode?.Trim().ToUpperInvariant();
        // " 3, 1,1 " -> "1,3" (null when empty)
        request.AllowedPaymentModes = NormalizeIds(request.AllowedPaymentModes);
        request.ActiveInCenters = NormalizeIds(request.ActiveInCenters);

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdatePanelAsync(request, _currentUser.UserName);

        if (result.Result == PanelSaveStatus.DuplicateName)
            throw new ConflictException(
                $"Panel name '{request.PanelName}' is already used by another panel of center {request.CenterId}.");
        if (result.Result == PanelSaveStatus.DuplicateCode)
            throw new ConflictException(
                $"Panel code '{request.PanelCode}' is already used by another panel of center {request.CenterId}.");

        return result;
    }

    private static string? NormalizeIds(string? ids)
    {
        var list = (ids ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .Distinct()
            .Order()
            .ToList();
        return list.Count == 0 ? null : string.Join(',', list);
    }
}
