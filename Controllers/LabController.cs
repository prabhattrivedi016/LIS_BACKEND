using LisBackend.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LabController : ControllerBase
{
    /// <summary>Checks that the Lab API is reachable.</summary>
    [HttpGet]
    public IActionResult Get() =>
        Ok(ApiResponse<object>.Ok(null, "Lab API is running."));
}
