# LIS Backend – Architecture & Project Flow

This document explains how the LIS backend is built and how a request travels through it,
from the HTTP call down to SQL Server and back. For setup steps see [README.md](README.md).

---

## 1. High-level architecture

```mermaid
flowchart LR
    Client["Frontend / Swagger / REST client"]

    subgraph API["ASP.NET Core 8 Web API (LisBackend)"]
        direction TB
        MW["Middleware pipeline<br/>logging · exceptions · CORS · rate limit · JWT"]
        C["Controllers<br/>Admin · User · Home · Lab"]
        S["Services<br/>business rules · cache · login/OTP/tokens"]
        R["Repositories<br/>Dapper → stored procedures"]
        MW --> C --> S --> R
    end

    DB[("SQL Server<br/>LISDB<br/>tables + dbo.usp_* SPs")]
    Redis[("Redis<br/>cache")]
    SMS["SMS Guru<br/>(OTP SMS)"]
    Logs["Serilog<br/>Logs/log-YYYYMMDD.txt"]

    Client -- "HTTPS / JSON" --> MW
    R -- "Microsoft.Data.SqlClient" --> DB
    S --> Redis
    S --> SMS
    MW -.-> Logs
```

**Layered design** – each layer only talks to the one below it, always through an interface:

| Layer | Folder | Responsibility | Must not |
|---|---|---|---|
| Controller | `Controllers/` | Bind the DTO, call the service, map the outcome to an HTTP status + `ApiResponse<T>` | Contain business rules or SQL |
| Service | `Services/` | Validation that needs data, duplicate checks, caching, audit user, login rules | Talk HTTP or build SQL |
| Repository | `Repositories/` | Call one stored procedure per method with Dapper, convert `int?` flags to `bool` | Contain business rules |
| Database | `Database/` | Tables (migrations) and stored procedures (all SQL lives here) | — |

All interfaces are wired in `Extensions/ServiceCollectionExtensions.cs`.
A class that is not registered there fails **at runtime**, not at build time.

---

## 2. Startup (`Program.cs`)

```mermaid
flowchart TB
    A[WebApplication.CreateBuilder] --> B[Serilog from appsettings]
    B --> C[AddControllers]
    C --> D[AddSwaggerDocumentation<br/>+ QUERY verb support]
    D --> E[AddApplicationServices<br/>SQL factory · Redis · repos · services · SMS client]
    E --> F[AddJwtAuthentication<br/>Jwt:Key from user-secrets]
    F --> G[AddApiRateLimiting]
    G --> H[AddCors · ForwardedHeaders]
    H --> I[Build & configure pipeline]
```

## 3. Request pipeline (middleware order)

Every request passes through these steps in this order:

```mermaid
flowchart TB
    In([HTTP request]) --> FH[UseForwardedHeaders<br/>real client IP behind proxy]
    FH --> LOG[RequestResponseLoggingMiddleware<br/>logs body, masks password/token/secret]
    LOG --> EX[ExceptionMiddleware<br/>ConflictException → 409, others → 500]
    EX --> SW{Development?}
    SW -- yes --> SWG[Swagger UI]
    SW -- no --> HTTPS[HSTS + HTTPS redirect]
    SWG --> CORS[UseCors]
    HTTPS --> CORS
    CORS --> RL[UseRateLimiter<br/>100/min per IP · strict 10/min → 429]
    RL --> AUTHN[UseAuthentication<br/>JWT + live session check]
    AUTHN --> AUTHZ[UseAuthorization<br/>Authorize → 401 / 403]
    AUTHZ --> CTRL[MapControllers → action]
    CTRL --> Out([ApiResponse JSON])
```

Notes:
- Logging is first so even 429s and unhandled errors are logged.
- HTTPS redirection is only used outside Development; in Development it breaks Swagger's
  PATCH/PUT/DELETE calls ("Failed to fetch").

---

## 4. Typical data request flow

Example: `GET api/Admin/centerMaster?isActive=1`

```mermaid
sequenceDiagram
    autonumber
    participant UI as Client
    participant MW as Middleware (JWT + session)
    participant C as AdminController
    participant S as CenterMasterService
    participant R as CenterMasterRepository
    participant DB as SQL Server (usp_GetCenterDetails)

    UI->>MW: GET centerMaster?isActive=1<br/>Authorization: Bearer token
    MW->>DB: usp_IsLoginSessionActive(sid, userId)
    DB-->>MW: session live
    MW->>C: bind [FromQuery] CenterDetailsQueryDto
    C->>S: get center details (query)
    S->>R: get center details (query)
    R->>DB: EXEC dbo.usp_GetCenterDetails @IsActive = 1
    DB-->>R: rows
    R-->>S: List<CenterDetailsDto> (Dapper maps by column name)
    S-->>C: data
    C-->>UI: 200 { success: true, message, data }
```

### Write request flow (create / update)

Example: `POST api/Admin/createUpdateCenterMaster` with a JSON body.

```mermaid
flowchart LR
    A["JSON body<br/>CreateUpdateCenterMasterDto"] --> B{"DataAnnotations<br/>valid?"}
    B -- no --> E400["400 Bad Request"]
    B -- yes --> C["Service adds<br/>ModifiedBy = token userName"]
    C --> D["Repository → EXEC<br/>usp_CreateUpdateCenterMaster"]
    D --> F{"SP result code"}
    F -- "new id / updated id" --> OK["200 / 201 + id"]
    F -- "duplicate" --> E409["409 Conflict"]
    F -- "not found / invalid ref" --> E404["404 / 400"]
```

Rules used by every write:
- `id = 0` → create, `id > 0` → update (one endpoint, one SP).
- `createdBy` / `lastModifiedBy` = logged-in user's `userName`, read from the token by
  `ICurrentUserService` — never sent by the client.
- Duplicates raise `ConflictException` in the service → `ExceptionMiddleware` returns 409.
- `uniqueId` (GUID) is generated by SQL Server, never sent by the API.

---

## 5. Login & session flow

The login is split into steps; **every step re-checks `userName` + `password`**, so no step can be skipped.
Login endpoints use the `strict` rate-limit policy (10/min per IP).

```mermaid
sequenceDiagram
    autonumber
    participant UI as Login page
    participant API as UserController / LoginService
    participant DB as SQL Server
    participant SMS as SMS Guru

    UI->>API: getLoginBranches {userName, password}
    API->>DB: usp_GetUserForLogin, usp_GetUserLoginBranches, usp_GetActiveLoginSessions
    API-->>UI: branches, isOtpRequired, isMultiLogin, activeSessions

    opt user chooses "Force logout" (single-login user already logged in)
        UI->>API: forceLogout {userName, password}
        API->>DB: usp_ForceLogoutUserSessions (logoutType = Forced)
    end

    opt OTP login type
        UI->>API: sendLoginOtp {userName, password, centerId}
        API->>DB: usp_CreateLoginOtp (hashed, 5 min, 30 s resend gap)
        API->>SMS: send 6-digit OTP
    end

    UI->>API: userLogin {userName, password, centerId, otp?, location?}
    alt single-login user still active elsewhere
        API-->>UI: 409 + activeSessions (OTP not consumed)
    else ok
        API->>DB: usp_VerifyLoginOtp, usp_CreateLoginSession
        API-->>UI: accessToken (15 min) + refreshToken + sessionId
    end

    UI->>API: refreshToken {sessionId, refreshToken}
    API->>DB: usp_RefreshLoginSession (rotates refresh token)

    UI->>API: userLogout (Bearer)
    API->>DB: usp_LogoutLoginSession (sid + userId from token)
```

### Token & session security

| Item | Detail |
|---|---|
| Access token | JWT HS256, 15 minutes; claims `userId`, `userName`, `centerId`, `sid` (sessionId) |
| Refresh token | 7 days, rotated on every refresh, stored per session in `LoginHistoryMaster` |
| Live session check | On every `[Authorize]` request, `usp_IsLoginSessionActive(sid, userId)` must return true — a logged-out or force-logged-out device is locked out immediately |
| Passwords | ASP.NET Core `PasswordHasher` (never logged or returned) |
| OTP | Stored only as a hash; 5 min expiry, 5 wrong attempts max |
| Secrets | `Jwt:Key`, `Sms:Username`, `Sms:Password` in `dotnet user-secrets`, never in the repo |

---

## 6. Database design

```mermaid
erDiagram
    CenterMaster ||--o{ CenterMaster : "homeCenterId (collection center → home center)"
    CenterMaster ||--o{ RateListMaster : "centerId"
    CenterMaster ||--o{ PaymentModeMaster : "centerId"
    CenterMaster ||--o{ LoginHistoryMaster : "centerId (login branch)"
    UserMaster ||--o{ LoginHistoryMaster : "userId"
    UserMaster ||--o{ LoginOtpMaster : "userId"
    PickListMaster ||--o{ UserMaster : "gender, loginType"
    PickListMaster ||--o{ PaymentModeMaster : "paymentModeTypeId"
    PickListMaster ||--o{ CenterMaster : "centerType"
```

| Table | Purpose |
|---|---|
| `CenterMaster` | Labs / branches. `homeCenterId` NULL = home center, otherwise a collection center |
| `UserMaster` | Users; `ActiveInCenters` = comma-separated center ids the user may log in to |
| `RateListMaster` | Rate lists per center (name unique per center) |
| `PaymentModeMaster` | Payment modes per center (name unique per center) |
| `PickListMaster` | Dropdown values (`id`, `name`, `value`) — centerType, gender, loginType, payModeType … |
| `LoginHistoryMaster` | One row per login session: sessionId, refresh token, IP, location, logout type |
| `LoginOtpMaster` | Hashed login OTPs with expiry and attempt count |

Common columns: every table has `uniqueId UNIQUEIDENTIFIER DEFAULT NEWID()`, `isActive BIT`,
`createdBy` / `createdOn`, `lastModifiedBy` / `lastModifiedOn`.

### Database change workflow

```mermaid
flowchart LR
    A[Need a table change] --> B["Database/Migrations/NNN_Description.sql<br/>(re-runnable, guarded with IF NOT EXISTS)"]
    C[Need a new query] --> D["Database/StoredProcedures/usp_VerbEntity.sql<br/>(CREATE OR ALTER)"]
    B --> E[sqlcmd -i file.sql → LISDB]
    D --> E
    E --> F[Commit the .sql file — it is the source of truth]
```

---

## 7. API conventions

| Convention | Rule |
|---|---|
| Response envelope | Always `ApiResponse<T>` → `{ success, message, data }` |
| Return type | `IActionResult` (keeps Swagger schema sections hidden) |
| Reads | `GET` + `[FromQuery] <Name>QueryDto`, camelCase query names |
| Create / update | `POST createUpdate<Entity>` + JSON body |
| Partial update | `PATCH update<Entity>Status` |
| Search | HTTP `QUERY` method + JSON body of filters (empty body = all) |
| Flags | `1` / `0` as `int?` in DTOs, `BIT` in SQL; never `true/false` in the API |
| Routes | camelCase, one segment, e.g. `api/Admin/getUserMaster` |
| SQL | Stored procedures only, parameterised — no string-built SQL |

### Adding a new API (checklist)

1. Migration (if a table changes) in `Database/Migrations/`.
2. Stored procedure in `Database/StoredProcedures/`, deploy with `sqlcmd`.
3. DTOs in `Models/DTOs/<Module>/` (SP column aliases = DTO property names).
4. Repository interface + class.
5. Service interface + class.
6. Controller action.
7. Register repository and service in `Extensions/ServiceCollectionExtensions.cs`.
8. `dotnet build` → 0 errors; test from Swagger or `LisBackend.http`.

---

## 8. Cross-cutting concerns

| Concern | Where | Behaviour |
|---|---|---|
| Error handling | `Middleware/ExceptionMiddleware.cs` | `ConflictException` → 409; anything else → 500 (message hidden outside Development) |
| Request logging | `Middleware/RequestResponseLoggingMiddleware.cs` | Logs method, path, status, time, bodies; masks `password`, `token`, `secret` … |
| Rate limiting | `Extensions/RateLimitingExtensions.cs` | Global 100/min per IP; `strict` 10/min for login endpoints |
| Authentication | `Extensions/AuthenticationExtensions.cs` | JWT validation + live-session check; 401/403 in `ApiResponse` format |
| Current user | `Services/CurrentUserService.cs` | Reads `userId`, `userName`, `centerId`, `sid` from the token |
| Caching | `Services/RedisCacheService.cs` | `ICacheService` over Redis, key prefix `LIS:`, default 10 min (available to services) |
| Swagger | `Extensions/SwaggerExtensions.cs` | Shows `QUERY` actions as POST tagged `[QUERY]` and sends real QUERY requests |
| Client IP | `Extensions/HttpContextExtensions.cs` | `GetClientIpAddress()` (honours `X-Forwarded-For`) |
