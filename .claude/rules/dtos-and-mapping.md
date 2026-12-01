---
paths:
  - "Models/**/*.cs"
---

# DTO and data-mapping rules

Folder: `Models/DTOs/<Module>/` (e.g. `Models/DTOs/CenterMaster/`). Namespace matches folder.

## Kinds of DTO

| Kind | Name | Purpose |
|---|---|---|
| Query input | `<Entity><Action>QueryDto` / `<Entity><Action>Dto` | Filters from query string |
| Body input | `<Entity>RequestDto` | POST/PUT/PATCH bodies (only when query string is unsuitable) |
| Result | `<Entity><Something>Dto` | Rows returned by a stored procedure |
| Entity | `Models/Entities/<Table>.cs` | Exact table shape |

## Input DTOs (query string)

```csharp
public class CenterStatusUpdateDto
{
    /// <summary>The center to update.</summary>
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = make active, 0 = make inactive.</summary>
    [FromQuery(Name = "isActive")]
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
```

- Every property has `[FromQuery(Name = "camelCase")]` so Swagger shows camelCase names.
- **Use nullable types (`int?`, `string?`) for every input**, even required ones.
  `[Required]` on a non-nullable `int` never fires (it defaults to 0).
- Optional filter = nullable with no `[Required]`; `null` is passed to the SP as "no filter".
- Flags: `int?` + `[Range(0, 1)]`, documented as `1 = ..., 0 = ...`. Never `bool`.
- Ids: `[Range(1, int.MaxValue)]`.
- Strings: `[MaxLength(n)]` matching the column's `varchar(n)`.
- Error messages use the camelCase query name: `"centerId is required."`.

## Result DTOs (SP output) — how Dapper maps

Dapper sets a property when **an SP result column has the same name, ignoring case**.

| SP column | DTO property | Maps? |
|---|---|---|
| `centerId` | `CenterId` | yes |
| `center_id` | `CenterId` | **no** — alias it in SQL: `center_id AS CenterId` |
| `CenterName` | `Name` | **no** — rename the property or alias the column |
| extra column | (none) | ignored silently |
| (none) | extra property | left at default (null/0) silently |

Because mismatches fail **silently**, always verify a new result DTO by running the SP
and the endpoint and checking every field is populated.

Type mapping (SQL → C#). Use nullable C# types for every nullable column:

| SQL | C# |
|---|---|
| `int` | `int` / `int?` |
| `bigint` | `long` / `long?` |
| `bit` `isActive` | **`int` / `int?`** — the API returns `isActive` as `1` / `0`, never `true` / `false` (Dapper converts the bit) |
| other `bit` | `bool` / `bool?` |
| `varchar`, `nvarchar`, `char` | `string?` |
| `decimal(p,s)`, `money` | `decimal` / `decimal?` |
| `float` | `double` / `double?` |
| `date` (date only, e.g. dob) | `DateOnly?` → JSON `"yyyy-MM-dd"` (Dapper maps it fine) |
| `datetime`, `datetime2` | `DateTime` / `DateTime?` |
| `datetimeoffset` | `DateTimeOffset` / `DateTimeOffset?` |
| `uniqueidentifier` | `Guid` / `Guid?` |
| `time` | `TimeSpan` / `TimeSpan?` |

Look up column types with:

```powershell
sqlcmd -S localhost -E -d LISDB -C -W -Q "SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='<Table>' ORDER BY ORDINAL_POSITION"
```

## Response envelope

`Models/Common/ApiResponse.cs` — `{ success, message, data }`. JSON is camelCase
(ASP.NET default), so `CenterId` is serialized as `centerId`.
