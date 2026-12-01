using LisBackend.Models.DTOs.PickListMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class PickListMasterService : IPickListMasterService
{
    private readonly IPickListMasterRepository _repository;

    public PickListMasterService(IPickListMasterRepository repository) => _repository = repository;

    // FieldName is guaranteed present by the DTO's [Required] check.
    public Task<IEnumerable<PickListMasterDto>> GetPickListMasterAsync(PickListMasterQueryDto query) =>
        _repository.GetPickListMasterAsync(query.FieldName!.Trim());
}
