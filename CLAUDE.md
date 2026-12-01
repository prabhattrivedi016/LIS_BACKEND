# LIS Backend

ASP.NET Core 8 Web API for a Laboratory Information System (LIS).
Data access is **Dapper + SQL Server stored procedures** (no Entity Framework).

## Stack

| Concern | Choice | Notes |
|---|---|---|
| Runtime | .NET 8 (`net8.0`) | `global.json` pins SDK 8.0.x. Do not retarget. |
| Data access | Dapper 2.1 | Stored procedures only for new work |
| SQL driver | Microsoft.Data.SqlClient **6.1.3** | **Do not upgrade to 7+/8+** — those builds throw "not supported on this platform" on net8.0 |
| Database | SQL Server, database `LISDB`, Windows auth | Connection string `ConnectionStrings:LISDB` |
| Cache | Redis via `ICacheService` | Docker container `redis-server` on `localhost:6379` |
| Logging | Serilog | Daily file `Logs/log-YYYYMMDD.txt`, 30 days kept |
| Docs | Swashbuckle (Swagger) | `/swagger` in Development |
| Rate limiting | Built-in ASP.NET Core | 100 req/min per IP global; `strict` policy 10/min |

## Commands

```powershell
dotnet build                     # must end with 0 Error(s)
dotnet run                       # http://localhost:38605/swagger
sqlcmd -S localhost -E -d LISDB -C -b -i Database\StoredProcedures\<file>.sql   # deploy an SP
sqlcmd -S localhost -E -d LISDB -C -W -Q "EXEC dbo.<sp> ..."                  # run an SP
```

If `dotnet build` fails with a file-lock error, a previous `LisBackend` process is still running:
`Get-Process LisBackend | Stop-Process -Force`, then build again.

## Folder layout

```
Controllers/                  HTTP only: bind input, call service, shape ApiResponse
Services/                     Business rules; Interfaces/ holds I<Name>Service
Repositories/                 Dapper calls to stored procedures; Interfaces/ holds I<Name>Repository
Models/Entities/              One class per table, properties = table columns
Models/DTOs/<Module>/         Request DTOs (query/body) and result DTOs (SP output)
Models/Common/ApiResponse.cs  Response envelope for every endpoint
Data/                         IDbConnectionFactory / SqlConnectionFactory
Database/StoredProcedures/    One .sql file per SP (source of truth, CREATE OR ALTER)
Database/Migrations/          Numbered, re-runnable table changes (NNN_Description.sql)
Middleware/                   Exception handling, request/response logging
Extensions/                   DI registration (ServiceCollectionExtensions), rate limiting
Exceptions/                   Custom exceptions mapped to HTTP codes by ExceptionMiddleware
```

## Request flow

```
Controller  ->  Service  ->  Repository  ->  dbo.usp_*  (SQL Server)
   |              |              |
 binds DTO    rules/cache    Dapper maps SP columns -> DTO properties
 returns ApiResponse<T>
```

Every layer goes through an interface, registered in
`Extensions/ServiceCollectionExtensions.cs`. **A new repository or service that is
not registered there fails at runtime, not at build time.**

## Core conventions (details in `.claude/rules/`)

1. **Every endpoint returns `IActionResult`**, never `ActionResult<T>` — this keeps the
   Swagger response schema/example section hidden (agreed with the team).
2. **Every response body is `ApiResponse<T>`**: `{ success, message, data }`.
   Use `ApiResponse<T>.Ok(data, message)` / `ApiResponse<object>.Fail(message)`.
3. **Input comes from the query string** via a DTO bound with `[FromQuery] <Name>Dto`.
   Each property has `[FromQuery(Name = "camelCase")]`.
   **Exceptions:**
   - Create/update endpoints that send a whole record use a JSON body
     (`[FromBody] CreateUpdate<Entity>Dto`).
   - **Search endpoints use the HTTP `QUERY` method** with filters in a JSON body:
     `[AcceptVerbs("QUERY", Route = "search<Entity>")]` +
     `[FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] Search<Entity>QueryDto?`
     (empty body = no filters). OpenAPI 3.0 has no QUERY verb, so `Extensions/SwaggerExtensions.cs`
     lists QUERY actions as POST tagged `[QUERY]`, and a Swagger UI request interceptor turns
     "Try it out" into a real QUERY request. New QUERY actions are picked up automatically.
     The interceptor JS must stay one line with no double quotes (Swashbuckle embeds it in
     `JSON.parse('...')`; breaking that blanks the whole Swagger page).
4. **Flags are `int?` 1/0** (`[Range(0, 1)]`) in input DTOs, converted to `bool` in the
   repository for `BIT` SP parameters. Never expose `bool` query params.
   **`isActive` is `1` / `0` everywhere** — in request bodies, query strings *and* responses:
   result DTOs and entities declare it `int` (the column stays `BIT`, which SQL Server stores as 1/0).
5. **Routes are camelCase, one segment**. Reads use the table name; writes are
   verb + table + detail: `GET api/Admin/centerMaster`, `PATCH api/Admin/updateCenterMasterStatus`.
   Partial updates (status flips, single fields) use **PATCH**, not PUT.
6. **New database access uses stored procedures** named `dbo.usp_<Verb><Entity>`,
   saved in `Database/StoredProcedures/` and deployed to LISDB.
7. **Dapper maps by column name (case-insensitive)** — SP column aliases must match
   DTO property names.
8. **Every table has a `uniqueId UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID()` column** (unique,
   generated by SQL Server, never sent by the API) — existing tables got it in migration 008,
   new tables include it in their `CREATE TABLE`. Read SPs return it; DTOs map it as `Guid UniqueId`.
   See `.claude/rules/stored-procedures.md`.
9. **`createdBy` / `lastModifiedBy` = the logged-in user's `userName`** (`VARCHAR(50)`, migration 010),
   never a UserId and never sent by the client. Services inject `ICurrentUserService` (reads the
   access token's `userName` claim) and pass `_currentUser.UserName` to the repository; write SPs take
   `@ModifiedBy VARCHAR(50)` (set `createdBy` on INSERT, `lastModifiedBy` on UPDATE).
   `AdminController` is `[Authorize]`: every master call needs `Authorization: Bearer <accessToken>`.

## Status codes

| Case | Code | How |
|---|---|---|
| Success | 200 | `Ok(ApiResponse<T>.Ok(...))` |
| Created | 201 | `CreatedAtAction(...)` |
| Validation fails (DataAnnotations) | 400 | Automatic via `[ApiController]` |
| Id not found / 0 rows affected | 404 | `NotFound(ApiResponse<object>.Fail(...))` |
| Duplicate / conflict | 409 | `throw new ConflictException(...)` in service |
| Rate limit | 429 | Automatic |
| Unhandled error | 500 | `ExceptionMiddleware` (message hidden outside Development) |

## Existing modules

| Endpoint | SP | DTOs |
|---|---|---|
| `GET api/Admin/centerMaster?centerId=&isActive=&isHomeCenter=` (all optional, combined with AND; `isHomeCenter` 1 = `homeCenterId` NULL, 0 = collection center) | `dbo.usp_GetCenterDetails` | `CenterDetailsQueryDto` -> `CenterDetailsDto` |
| `PATCH api/Admin/updateCenterMasterStatus?centerId=&isActive=` | `dbo.usp_UpdateCenterStatus` | `CenterStatusUpdateDto` |
| `QUERY api/Admin/searchCenterMaster` (JSON body: fromDate, toDate, centerName, centerCode, isActive, address, pincode, centerType, email, contact — all optional; text = contains, dates on `createdOn`) | `dbo.usp_SearchCenterMaster` | `SearchCenterMasterQueryDto` -> `CenterDetailsDto` |
| `POST api/Admin/createUpdateCenterMaster` (JSON body; `centerId` 0 = create, >0 = update; `homeCenterId` = home center of a collection center, must be another existing center) | `dbo.usp_CreateUpdateCenterMaster` | `CreateUpdateCenterMasterDto` -> `CenterSaveResultDto` |
| `POST api/Admin/createUpdateUserMaster` (JSON body; `userId` 0 = create, >0 = update; `gender` must be a value of the `gender` pick list (else 400, result -6); `userName` unique; empty `password`/`profilePassword` on update = keep; `isMultiLogin` 1/0 optional (create = 0, update = keep); `activeInCenters` = center ids the user can log in to, "1,2,3" (no mapping table; each id must exist); passwords hashed with ASP.NET Core `PasswordHasher`) | `dbo.usp_CreateUpdateUserMaster` | `CreateUpdateUserMasterDto` -> `UserSaveResultDto` |
| `GET api/Admin/getUserMaster?userId=&isActive=` (no password hashes; includes `loginTypeName` from PickListMaster) | `dbo.usp_GetUserMaster` | `UserMasterQueryDto` -> `UserMasterDto` |
| `PATCH api/Admin/updateUserMasterStatus?userId=&isActive=` (sets LastModifiedOn + IpAddress) | `dbo.usp_UpdateUserStatus` | `UserStatusUpdateDto` |
| `QUERY api/Admin/searchUserMaster` (JSON body: fromDate, toDate, name, userName, contact, email, address = contains; gender, isActive, loginType, isMultiLogin = exact; dates on `CreatedOn`) | `dbo.usp_SearchUserMaster` | `SearchUserMasterQueryDto` -> `UserMasterDto` |
| `GET api/Admin/getRateListMaster?rateListId=&centerId=&isActive=` (all optional; table `dbo.RateListMaster`, migrations 006–007) | `dbo.usp_GetRateListMaster` | `RateListMasterQueryDto` -> `RateListMasterDto` |
| `POST api/Admin/createUpdateRateListMaster` (JSON body; `rateListId` 0 = create, >0 = update; `centerId` required, must exist; `rateListName` max 100, unique per center; `isActive` 1/0 (no separate status API); sets createdBy/createdOn or modifiedBy/modifiedOn) | `dbo.usp_CreateUpdateRateListMaster` | `CreateUpdateRateListMasterDto` -> `RateListSaveResultDto` |
| `GET api/Admin/getPaymentModeMaster?paymentModeId=&centerId=&isActive=` (all optional; table `dbo.PaymentModeMaster`, migration 012; returns `paymentModeTypeName` from PickListMaster) | `dbo.usp_GetPaymentModeMaster` | `PaymentModeMasterQueryDto` -> `PaymentModeMasterDto` |
| `POST api/Admin/createUpdatePaymentModeMaster` (JSON body; `paymentModeId` 0 = create, >0 = update; `centerId` must exist; `paymentModeTypeId` = PickListMaster id of `payModeType` (else 400); `paymentModeName` max 100, unique per center (409); `isRefundAllowed` / `isActive` 1/0; sets createdBy/createdOn or lastModifiedBy/lastModifiedOn) | `dbo.usp_CreateUpdatePaymentModeMaster` | `CreateUpdatePaymentModeMasterDto` -> `PaymentModeSaveResultDto` |

| `GET api/Home/getPickListMaster?fieldName=centerType` (dropdown values; unknown name = empty list) | `dbo.usp_GetPickListMaster` | `PickListMasterQueryDto` -> `PickListMasterDto` |

Controllers: `Admin`, `Home`, `User`, `Lab` (`api/<Name>`). Lab only has a ping GET so far.
Pick lists (dropdown values such as `centerType`) live in `dbo.PickListMaster` (`id`, `name`, `value`).

### Login (`UserController`, `LoginService`, migration 009)

Every step re-checks `userName` + `password` (ASP.NET `PasswordHasher`, same as UserMaster), so none can be skipped.
The three login endpoints use the `strict` rate-limit policy.

| Endpoint (JSON body) | Does | SPs |
|---|---|---|
| `POST api/User/getLoginBranches` `{ userName, password }` | 401 wrong credentials (same message for unknown user), 403 inactive / no branch. Returns `branches` (active centers in `ActiveInCenters`), `loginTypeName` (PickListMaster `loginType`: withoutOTP / withOTP), `isOtpRequired`, `isMultiLogin`, `maskedContact`, and for `isMultiLogin = 0` the user's `activeSessions` (centerName, loginOn, location) | `usp_GetUserForLogin`, `usp_GetUserLoginBranches`, `usp_GetActiveLoginSessions` |
| `POST api/User/forceLogout` `{ userName, password }` | Only when the **user chooses** "Force logout" on the login page: ends all the user's live sessions (`logoutType = 'Forced'`, their tokens stop working at once); returns `forcedLogoutCount`. The UI then continues with the OTP popup / login | `usp_ForceLogoutUserSessions` |
| `POST api/User/sendLoginOtp` `{ userName, password, centerId }` | withOTP users only: 6-digit OTP to the registered mobile (SMS Guru, `ISmsSender`), stored as an HMAC hash in `LoginOtpMaster`; 5 min, 5 wrong tries, 30 s resend gap (429) | `usp_CreateLoginOtp` |
| `POST api/User/userLogin` `{ userName, password, centerId, otp?, latitude?, longitude?, location? }` | Checks OTP (withOTP; success sets `UserMaster.IsContactVerified = 1`). `isMultiLogin = 0` and still logged in elsewhere: **409** with `data.activeSessions`, checked before the OTP (so the OTP is not used up) — nothing is ever logged out automatically; the user must call `forceLogout` first, then retry with the same OTP. Creates the `LoginHistoryMaster` row (sessionId = NEWID, client IP via `HttpContext.GetClientIpAddress()`) and returns userId, userName, centerId, sessionId, tokenType, accessToken (+ expiry), refreshToken, email, contact, isContactVerified, isEmailVerified, contactVerificationRequired | `usp_VerifyLoginOtp`, `usp_CreateLoginSession` |
| `POST api/User/refreshToken` `{ sessionId, refreshToken }` | New access token + rotated refresh token; 401 if the session ended or the token is wrong/expired | `usp_RefreshLoginSession` |
| `POST api/User/userLogout` (Bearer) | Ends the live session whose `sessionId` (`sid` claim) **and** `userId` (`userId` claim) match the token — one user can never end another user's session | `usp_LogoutLoginSession` (index `IX_LoginHistoryMaster_sessionId_userId`, migration 011) |

- Access token: JWT HS256, `Jwt:AccessTokenMinutes` (15), claims `userId`, `userName`, `centerId` (login branch),
  `sid` (sessionId), plus the standard `sub` / `unique_name`. `ICurrentUserService` reads them back.
  `AddJwtAuthentication` also rejects tokens whose session is no longer live (`usp_IsLoginSessionActive`),
  so a forced-out device is locked out at once. `[Authorize]`: `AdminController` (all) and `User/userLogout`; the per-request session check matches sessionId + userId;
  `Home` and the login endpoints stay open.
- Secrets live in **user-secrets** (`dotnet user-secrets list`): `Jwt:Key`, `Sms:Username`, `Sms:Password`.
- `Sms:Enabled` is `false` in `appsettings.Development.json`: the OTP is logged and returned in `data.otp`
  instead of being sent. `Sms:OtpMessageTemplate` must be the DLT-approved text of `Sms:DltContentId`
  (`{otp}`, `{minutes}` are replaced) — sending fails while it is empty.
- Latitude / longitude / location come from the client (browser geolocation + Google); the API only stores them.

## Adding a new API

Use the `/add-api` skill, or follow `.claude/skills/add-api/SKILL.md` by hand.

## Don'ts

- Don't write inline SQL for new endpoints — add a stored procedure.
- Don't build SQL with string concatenation/interpolation of user input.
- Don't return entities or anonymous objects directly — wrap in `ApiResponse<T>`.
- Don't log or return passwords/tokens. The logging middleware masks `password`, `token`,
  `secret` etc. — keep those property names for sensitive fields so masking works.
- Don't change `TargetFramework`, the SqlClient version, or `global.json`.
- Don't move `UseHttpsRedirection()` out of the non-Development branch in `Program.cs` —
  in Development it redirects Swagger's http://localhost:5280 calls to https://localhost:7074
  and the browser blocks PATCH/PUT/DELETE with "Failed to fetch".
