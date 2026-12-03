using LisBackend.Models.DTOs.SalesMaster;

namespace LisBackend.Services.Interfaces;

public interface ISalesMasterService
{
    Task<IEnumerable<SalesMasterDto>> GetSalesMasterAsync(SalesMasterQueryDto query);

    /// <summary>
    /// Creates (salesId = 0) or updates a sales person. Throws ConflictException when the
    /// salesCode is already used by another sales person of the same center.
    /// </summary>
    Task<SalesSaveResultDto> CreateUpdateSalesAsync(CreateUpdateSalesMasterDto request, string? ipAddress);
}
