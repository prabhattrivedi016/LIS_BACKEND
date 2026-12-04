using LisBackend.Exceptions;
using LisBackend.Models.DTOs.LabMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class LabMasterService : ILabMasterService
{
    private readonly ILabMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public LabMasterService(ILabMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    private static readonly Dictionary<string, string> OptionLabels = new()
    {
        ["testMethod"] = "Test method",
        ["sampleRejection"] = "Sample rejection remark",
        ["sampleRemark"] = "Sample remark",
    };

    public Task<IEnumerable<SampleContainerColorDto>> GetContainerColorsAsync(LabMasterQueryDto query) =>
        _repository.GetContainerColorsAsync(query);

    public Task<IEnumerable<SampleTypeDto>> GetSampleTypesAsync(LabMasterQueryDto query) =>
        _repository.GetSampleTypesAsync(query);

    public async Task<LabSaveResultDto> CreateUpdateSampleTypeAsync(CreateUpdateSampleTypeDto request)
    {
        request.SampleTypeName = request.SampleTypeName?.Trim();
        var result = await _repository.CreateUpdateSampleTypeAsync(request, _currentUser.UserName);
        if (result.Result == LabSaveStatus.Duplicate)
            throw new ConflictException($"Sample type '{request.SampleTypeName}' already exists.");
        return result;
    }

    public Task<IEnumerable<LabOptionDto>> GetOptionsAsync(LabOptionQueryDto query) =>
        _repository.GetOptionsAsync(query);

    public async Task<LabSaveResultDto> CreateUpdateOptionAsync(CreateUpdateLabOptionDto request)
    {
        request.OptionName = request.OptionName?.Trim();
        var result = await _repository.CreateUpdateOptionAsync(request, _currentUser.UserName);
        if (result.Result == LabSaveStatus.Duplicate)
            throw new ConflictException(
                $"{OptionLabels.GetValueOrDefault(request.OptionType ?? "", "Option")} '{request.OptionName}' already exists.");
        return result;
    }

    public Task<IEnumerable<InvestigationDto>> GetInvestigationsAsync(InvestigationQueryDto query) =>
        _repository.GetInvestigationsAsync(query);

    public Task<IEnumerable<InvestigationCommentDto>> GetInvestigationCommentsAsync(InvestigationCommentQueryDto query) =>
        _repository.GetInvestigationCommentsAsync(query);

    public async Task<LabSaveResultDto> CreateUpdateInvestigationCommentAsync(CreateUpdateInvestigationCommentDto request)
    {
        request.CommentName = request.CommentName?.Trim();
        request.CommentValue = request.CommentValue?.Trim();
        var result = await _repository.CreateUpdateInvestigationCommentAsync(request, _currentUser.UserName);
        if (result.Result == LabSaveStatus.Duplicate)
            throw new ConflictException($"Comment '{request.CommentName}' already exists for this investigation.");
        return result;
    }
}
