# LIS_BACKEND

Backend API for a **Laboratory Information System (LIS)**, built with **ASP.NET Core 8 Web API**,
**Dapper** and **SQL Server stored procedures**.

> For the full request flow, login/session design and architecture diagrams, see
> **[ARCHITECTURE.md](ARCHITECTURE.md)**.

---

## Tech stack

| Concern | Choice |
|---|---|
| Runtime | .NET 8 (`net8.0`, SDK pinned by `global.json`) |
| Data access | Dapper 2.1 + SQL Server stored procedures (no Entity Framework) |
| SQL driver | Microsoft.Data.SqlClient **6.1.3** (do not upgrade to 7+, it fails on net8.0) |
| Database | SQL Server, database `LISDB`, Windows authentication |
| Cache | Redis (`localhost:6379`) |
| Auth | JWT Bearer (HS256) + refresh tokens + server-side session check |
| Logging | Serilog, daily file `Logs/log-YYYYMMDD.txt` (30 days kept) |
| API docs | Swagger (Swashbuckle) at `/swagger` in Development |
| Rate limiting | Built-in ASP.NET Core rate limiter (100 req/min per IP, `strict` = 10/min) |
| SMS (OTP) | SMS Guru gateway |

## Prerequisites

- .NET 8 SDK
- SQL Server (local instance; the `LISDB` database is created by `Database\Deploy.ps1`)
- `sqlcmd` (for deploying migrations and stored procedures)
- Docker (for Redis) — or any Redis on `localhost:6379`

## Getting started

### 1. Clone

```powershell
git clone https://github.com/prabhattrivedi016/LIS_BACKEND.git
cd LIS_BACKEND
```

### 2. Start Redis

```powershell
docker run -d --name redis-server -p 6379:6379 redis
```

### 3. Create the database objects

One script creates the database (if missing), runs every migration in order, then every
stored procedure, and stops at the first error:

```powershell
# new system: also creates the first center + admin user (only while UserMaster is empty)
powershell -ExecutionPolicy Bypass -File .\Database\Deploy.ps1 -AdminUserName admin -AdminPassword '<strong password>'

# existing system, after every pull
powershell -ExecutionPolicy Bypass -File .\Database\Deploy.ps1
```

Options: `-Server 'HOST\INSTANCE'`, `-Database LISDB`, `-SqlUser` / `-SqlPassword` (SQL login instead
of Windows login), `-CenterName 'Main Center'`. `000_Baseline.sql` creates the original tables
(`CenterMaster`, `UserMaster`, `PickListMaster`, `UserFavoriteRoleMaster`) and the pick-list values.
If the connection string is not `localhost` / `LISDB`, change `ConnectionStrings:LISDB` in `appsettings.json`.

Migrations are numbered (`NNN_Description.sql`) and re-runnable; stored procedures use `CREATE OR ALTER`.

### 4. Set the secrets (never committed)

```powershell
dotnet user-secrets set "Jwt:Key"      "<random string, at least 32 bytes>"
dotnet user-secrets set "Sms:Username" "<sms gateway user>"
dotnet user-secrets set "Sms:Password" "<sms gateway password>"
```

In Development, `Sms:Enabled` is `false`: the OTP is written to the log and returned in the
response (`data.otp`) instead of being sent by SMS.

### 5. Build and run

```powershell
dotnet build      # must end with 0 Error(s)
dotnet run        # then open http://localhost:38605/swagger
```

If the build fails with a file-lock error, stop the old process first:
`Get-Process LisBackend | Stop-Process -Force`.

`LisBackend.http` contains ready-made sample requests for the VS Code / Visual Studio REST client.

## Project structure

```
Controllers/                  HTTP layer: bind input, call service, return ApiResponse
Services/                     Business rules, caching, login/OTP/token logic
Repositories/                 Dapper calls to stored procedures
Models/Entities/              One class per table
Models/DTOs/<Module>/         Request and result DTOs
Models/Common/                ApiResponse envelope, settings classes
Data/                         SQL connection factory
Database/Migrations/          Numbered, re-runnable table changes
Database/StoredProcedures/    One .sql file per stored procedure (source of truth)
Middleware/                   Global exception handling, request/response logging
Extensions/                   DI registration, JWT auth, Swagger, rate limiting
Exceptions/                   Custom exceptions mapped to HTTP status codes
.claude/                      Coding rules and the add-api skill for Claude Code
```

## API overview

All responses use one envelope:

```json
{ "success": true, "message": "…", "data": { } }
```

| Controller | Base route | Auth | What it covers |
|---|---|---|---|
| `UserController` | `api/User` | Open (except `userLogout`) | Login branches, OTP, login, force logout, refresh token, logout |
| `AdminController` | `api/Admin` | **Bearer token required** | Center, User, Rate List and Payment Mode masters |
| `HomeController` | `api/Home` | Open | Pick-list (dropdown) values |
| `LabController` | `api/Lab` | Open | Ping only (placeholder) |

### Admin masters

| Module | Read | Write | Search |
|---|---|---|---|
| Center | `GET centerMaster` | `POST createUpdateCenterMaster`, `PATCH updateCenterMasterStatus` | `QUERY searchCenterMaster` |
| User | `GET getUserMaster` | `POST createUpdateUserMaster`, `PATCH updateUserMasterStatus` | `QUERY searchUserMaster` |
| Rate List | `GET getRateListMaster` | `POST createUpdateRateListMaster` | — |
| Payment Mode | `GET getPaymentModeMaster` | `POST createUpdatePaymentModeMaster` | — |

Search endpoints use the HTTP **`QUERY`** method with a JSON body. Swagger shows them as `POST`
tagged `[QUERY]` and sends a real `QUERY` request from "Try it out".

### Login flow (summary)

1. `POST api/User/getLoginBranches` – check credentials, get branches / OTP requirement / active sessions
2. `POST api/User/forceLogout` – optional, only if the user chooses to end other sessions
3. `POST api/User/sendLoginOtp` – only for users with OTP login
4. `POST api/User/userLogin` – returns access token + refresh token + sessionId
5. `POST api/User/refreshToken` – rotate tokens
6. `POST api/User/userLogout` – end the current session

## Conventions

- Every endpoint returns `IActionResult` with an `ApiResponse<T>` body.
- Input from query string DTOs (`[FromQuery]`), except create/update (JSON body) and search (`QUERY` + JSON body).
- Flags are `1` / `0` (`int`), never `true` / `false`.
- Routes are camelCase; partial updates use `PATCH`.
- All new database access goes through stored procedures named `dbo.usp_<Verb><Entity>`.
- Every table has a `uniqueId UNIQUEIDENTIFIER` column; `createdBy` / `lastModifiedBy` store the logged-in `userName`.
- Every repository/service is registered in `Extensions/ServiceCollectionExtensions.cs`.

Detailed rules: [`CLAUDE.md`](CLAUDE.md) and [`.claude/rules/`](.claude/rules/).

## HTTP status codes

| Case | Code |
|---|---|
| Success | 200 |
| Created | 201 |
| Validation failed | 400 |
| Not logged in / bad token | 401 |
| Inactive user / not allowed | 403 |
| Not found | 404 |
| Duplicate / conflict | 409 |
| Too many requests | 429 |
| Server error | 500 |
