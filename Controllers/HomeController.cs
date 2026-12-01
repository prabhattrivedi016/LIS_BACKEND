using LisBackend.Models.Common;
using LisBackend.Models.DTOs.PickListMaster;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly IPickListMasterService _pickListService;

    public HomeController(IPickListMasterService pickListService) => _pickListService = pickListService;

    /// <summary>Checks that the Home API is reachable.</summary>
    [HttpGet]
    public IActionResult Get() =>
        Ok(ApiResponse<object>.Ok(null, "Home API is running."));

    /// <summary>
    /// Gets the values of one pick list (dropdown) using dbo.usp_GetPickListMaster.
    /// Example: ?fieldName=centerType
    /// </summary>
    [HttpGet("getPickListMaster")]
    public async Task<IActionResult> GetPickListMaster([FromQuery] PickListMasterQueryDto query)
    {
        var items = (await _pickListService.GetPickListMasterAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<PickListMasterDto>>.Ok(items, $"{items.Count} item(s) found."));
    }
}
