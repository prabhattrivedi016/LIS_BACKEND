---
name: add-api
description: Add a new LIS API endpoint backed by a SQL Server stored procedure, with DTOs, Dapper mapping, repository, service, controller action and DI registration. Use when asked to create/connect an API, endpoint, GET/POST/PUT/PATCH/DELETE, or wire a stored procedure to the backend.
---

# Add an SP-backed API endpoint

Follow every step in order. Conventions are in `CLAUDE.md` and `.claude/rules/`.

## 0. Gather inputs

Find out (ask only for what you can't determine):
- Table(s) and stored procedure name (given, or `dbo.usp_<Verb><Entity>`).
- HTTP verb (PATCH for partial updates like status), controller (`Admin` / `User` / `Lab` / `Home`)
  and route (one camelCase segment: reads = table name, e.g. `centerMaster`; writes = verb + table
  + detail, e.g. `updateCenterMasterStatus`).
- Input fields (query string by default) and which are required.

## 1. Inspect the database

```powershell
sqlcmd -S localhost -E -d LISDB -C -W -Q "SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='<Table>' ORDER BY ORDINAL_POSITION"
sqlcmd -S localhost -E -d LISDB -C -W -Q "SELECT OBJECT_ID('dbo.<sp>') AS SpId"
```

If the SP exists, read it: `EXEC sp_helptext 'dbo.<sp>'`. Note its parameters and the
exact result column names â€” those drive the DTO.

## 2. Stored procedure

- New SP: write `Database/StoredProcedures/<sp>.sql` per `.claude/rules/stored-procedures.md`,
  deploy with `sqlcmd ... -b -i`, run it once with `EXEC`.
- SP provided by the user: save it to that folder exactly as given, then deploy.
- Existing SP that differs from what's needed: ask before altering it.

## 3. DTOs â€” `Models/DTOs/<Entity>/`

- Input DTO: nullable props, `[FromQuery(Name = "camelCase")]`, `[Required]`/`[Range]`/`[MaxLength]`,
  flags as `int?` with `[Range(0, 1)]`.
- Result DTO (reads): one property per SP result column, same name, SQLâ†’C# types from
  `.claude/rules/dtos-and-mapping.md`, nullable for nullable columns.
- Reuse an existing DTO if the shape is identical.

## 4. Repository

- Add the method to `Repositories/Interfaces/I<Entity>Repository.cs` and implement it in
  `Repositories/<Entity>Repository.cs` (create both + register if the module is new).
- `DynamicParameters` with explicit `DbType`, `CommandType.StoredProcedure`, Dapper method
  chosen from the table in `.claude/rules/repositories-and-services.md`.

## 5. Service

- Add to `Services/Interfaces/I<Entity>Service.cs` and `Services/<Entity>Service.cs`.
- Business checks here (`ConflictException` for duplicates). Invalidate cache keys on writes.

## 6. Controller action

- `Task<IActionResult>`, `[FromQuery] <InputDto>`, `ApiResponse<T>` bodies, 404 when an id
  isn't found / 0 rows affected, `/// <summary>` naming the SP.

## 7. Register (new module only)

`Extensions/ServiceCollectionExtensions.cs`:
```csharp
services.AddScoped<I<Entity>Repository, <Entity>Repository>();
services.AddScoped<I<Entity>Service, <Entity>Service>();
```

## 8. Verify â€” do not skip

```powershell
Get-Process LisBackend -ErrorAction SilentlyContinue | Stop-Process -Force
dotnet build        # 0 Error(s)
$p = Start-Process dotnet -ArgumentList "run --no-build --urls http://localhost:5055" -PassThru -WindowStyle Hidden; Start-Sleep 8
Invoke-WebRequest "http://localhost:5055/api/<Controller>/<route>?..." -UseBasicParsing
Stop-Process -Id $p.Id -Force
```

Check:
- Happy path returns 200 and **every DTO field is populated** (a null/0 field usually means a
  column-name mismatch â€” fix the alias or property name).
- Unknown id â†’ 404; invalid/missing input â†’ 400 with the custom messages.
- Swagger (`/swagger/v1/swagger.json`) lists the params in camelCase with correct types.
- For write endpoints, test on a non-existent id first; if you change real rows, put them back
  and tell the user.

## 9. Update docs

Add the endpoint to the "Existing modules" table in `CLAUDE.md`.
