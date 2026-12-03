using LisBackend.Models.DTOs.SalesMaster;

namespace LisBackend.Repositories.Interfaces;

public interface ISalesMasterRepository
{
    /// <summary>Runs dbo.usp_GetSalesMaster. Null filters mean "all".</summary>
    Task<IEnumerable<SalesMasterDto>> GetSalesMasterAsync(SalesMasterQueryDto query);

    /// <summary>Runs dbo.usp_CreateUpdateSalesMaster. SalesId 0 = create, otherwise update.</summary>
    Task<SalesSaveResultDto> CreateUpdateSalesAsync(
        CreateUpdateSalesMasterDto request, string? modifiedBy, string? ipAddress);
}
