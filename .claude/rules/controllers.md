---
paths:
  - "Controllers/**/*.cs"
---

# Controller rules

Controllers are thin: bind input, call one service method, return `ApiResponse<T>`.
No SQL, no Dapper, no business rules here.

## Shape

```csharp
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly ICenterMasterService _centerService;

    public AdminController(ICenterMasterService centerService) => _centerService = centerService;

    /// <summary>Gets center details using dbo.usp_GetCenterDetails.</summary>
    [HttpGet("getCenterMaster")]
    public async Task<IActionResult> GetCenterDetails([FromQuery] CenterDetailsQueryDto query)
    {
        var centers = (await _centerService.GetCenterDetailsAsync(query)).ToList();

        if (query.CenterId.HasValue && centers.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Center {query.CenterId} not found."));

        return Ok(ApiResponse<IEnumerable<CenterDetailsDto>>.Ok(centers, $"{centers.Count} center(s) found."));
    }
}
```

## Must

- Return type is `Task<IActionResult>` (or `IActionResult`). **Never** `ActionResult<T>` —
  that makes Swagger show the response schema section, which the team removed on purpose.
- Every body is `ApiResponse<T>.Ok(...)` or `ApiResponse<object>.Fail(...)`.
- Inputs: one DTO with `[FromQuery]`. Don't add loose `int`/`bool` parameters.
- Routes: one camelCase segment (no slashes inside the action route).
  Reads = table name; writes = **verb first**, then table, then detail:
  - list/details: `[HttpGet("centerMaster")]` or verb-first `[HttpGet("getPickListMaster")]`
    (newer endpoints use `get<Table>`; follow whatever name the user gives)
  - search (many filters): `[AcceptVerbs("QUERY", Route = "searchCenterMaster")]` +
    `[Consumes("application/json")]` +
    `[FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchCenterMasterQueryDto? query`,
    then `query ?? new()`. Swagger shows it as POST `[QUERY] <Action>` and "Try it out" sends a
    real QUERY (handled in `Extensions/SwaggerExtensions.cs`, nothing to add per endpoint).
    Also add an example to `LisBackend.http`.
  - status change: `[HttpPatch("updateCenterMasterStatus")]`
  - create + update in one call: `[HttpPost("createUpdateCenterMaster")]` with
    `[FromBody] CreateUpdate<Entity>Dto` — id 0 = create, id > 0 = update (preferred pattern)
  - create only: `[HttpPost("insertCenterMaster")]`
  - full update only: `[HttpPut("updateCenterMaster")]`
  - delete: `[HttpDelete("deleteCenterMaster")]`
- HTTP verbs: GET simple read (few query params), **QUERY search with a JSON filter body**, POST create, **PATCH partial update (status flip, single field)**,
  PUT full-record update, DELETE remove.
- Put a `/// <summary>` on every action naming the stored procedure it uses.
- "Not found" → 404 when a specific id was requested and nothing came back, or when a
  write affected 0 rows. A filtered list that is empty is still 200 with `data: []`.
- Messages are short, human-readable sentences: `"Center 1 deactivated successfully."`

## Must not

- Inject repositories or `IDbConnectionFactory` into controllers — inject services only.
- Catch exceptions just to return 500 — `ExceptionMiddleware` already does that.
- Return `bool` flags as `true/false` in query params — use 1/0 (see `dtos-and-mapping.md`).

## Which controller

| Controller | Owns |
|---|---|
| `AdminController` | Masters/configuration: centers, branches, tests, users setup |
| `UserController` | Login, profile, user-facing account actions |
| `LabController` | Samples, results, lab workflow |
| `HomeController` | Dashboard / summary data |

If unsure, ask before creating a new controller.
