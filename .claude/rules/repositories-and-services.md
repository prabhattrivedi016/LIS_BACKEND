---
paths:
  - "Repositories/**/*.cs"
  - "Services/**/*.cs"
  - "Extensions/ServiceCollectionExtensions.cs"
---

# Repository and service rules

## Repository = Dapper + stored procedure, nothing else

```csharp
public async Task<IEnumerable<CenterDetailsDto>> GetCenterDetailsAsync(CenterDetailsQueryDto query)
{
    var parameters = new DynamicParameters();
    parameters.Add("@CenterId", query.CenterId, DbType.Int32);
    // Query sends 1/0; the SP parameter is BIT.
    parameters.Add("@IsActive", query.IsActive.HasValue ? query.IsActive == 1 : null, DbType.Boolean);

    using var connection = _db.CreateConnection();
    return await connection.QueryAsync<CenterDetailsDto>(
        "dbo.usp_GetCenterDetails",
        parameters,
        commandType: CommandType.StoredProcedure);
}
```

- Always `commandType: CommandType.StoredProcedure` and the schema-qualified name `dbo.usp_...`.
- Always `DynamicParameters` with an explicit `DbType` for each parameter. Parameter names
  match the SP exactly (`@CenterId`).
- Convert 1/0 flags to `bool` here (`IsActive == 1`) for `BIT` parameters.
- `using var connection = _db.CreateConnection();` per method. Dapper opens/closes it.
  Inject `IDbConnectionFactory`, never `IConfiguration` or a raw connection string.
- Async only (`QueryAsync`, `ExecuteScalarAsync`, ...).

Pick the Dapper method by what the SP returns:

| SP returns | Dapper call | Repository returns |
|---|---|---|
| Many rows | `QueryAsync<TDto>` | `IEnumerable<TDto>` |
| 0 or 1 row | `QuerySingleOrDefaultAsync<TDto>` | `TDto?` |
| One value (`SELECT @@ROWCOUNT`, new id) | `ExecuteScalarAsync<int>` | `int` / `bool` (`> 0`) |
| Nothing | `ExecuteAsync` | — (prefer making the SP return `@@ROWCOUNT`) |
| Several result sets | `QueryMultipleAsync` + `ReadAsync<T>()` per set, in order | a composite DTO |
| Output parameter | `parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output)` then `parameters.Get<int>("@NewId")` | `int` |

Write SPs return `SELECT @@ROWCOUNT AS RowsAffected;` so the repository can return
`rowsAffected > 0` and the controller can answer 404.

## Service = rules, caching, orchestration

- Takes and returns DTOs. Calls one or more repositories.
- Validation that needs the database (duplicate code, foreign key exists) lives here.
  Conflicts → `throw new ConflictException("...")` (becomes 409).
- `!`/`.Value` on nullable DTO fields is fine only for fields marked `[Required]`.
- **Audit user:** every write passes `_currentUser.UserName` (inject `ICurrentUserService`) as the
  repository's `string? modifiedBy` → SP `@ModifiedBy VARCHAR(50)` (`DbType.AnsiString, size: 50`).
  The SP stores it in `createdBy` on INSERT and `lastModifiedBy` on UPDATE. Never take it from the request body.
- Caching with `ICacheService` (Redis):
  - Read: `await _cache.GetOrSetAsync("centerMaster:all", () => _repository.X(), TimeSpan.FromMinutes(5))`
  - Key format: `<module>:<what>[:<id>]`. The `LIS:` prefix is added automatically.
  - **Every write that changes cached data must `RemoveAsync` the affected keys.**
  - Don't cache per-user or fast-changing lab data unless asked.

## Interfaces and DI

- Every repository/service has an interface in the sibling `Interfaces/` folder.
- Register both in `Extensions/ServiceCollectionExtensions.cs` as `AddScoped`:
  ```csharp
  services.AddScoped<ICenterMasterRepository, CenterMasterRepository>();
  services.AddScoped<ICenterMasterService, CenterMasterService>();
  ```
  Forgetting this builds fine but fails at runtime with "Unable to resolve service".
- Group methods by table/module: one `I<Entity>Repository` + `I<Entity>Service` per table.
