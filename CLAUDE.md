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
powershell -ExecutionPolicy Bypass -File .\Database\Deploy.ps1                 # whole DB: create + all migrations + all SPs
```

`Database\Deploy.ps1` runs `Migrations\*.sql` in name order (`000_Baseline.sql` first), then every SP,
with `sqlcmd -b -I`; `-AdminUserName` / `-AdminPassword` seed the first center + admin (`Database\Seed\FirstAdmin.sql`)
on a new system. A new migration must stay re-runnable so the script can run again on every pull.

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
10. **Every table has `createdBy`, `createdOn`, `lastModifiedBy`, `lastModifiedOn`, `uniqueId`, `ipAddress`** (migration 999;
   where a table keeps `modifiedBy` / `modifiedOn` / `updatedOn`, `lastModified*` are computed copies). `Data/SqlConnectionFactory`
   opens each request's connection with `SESSION_CONTEXT` `ipAddress` (= `GetClientIpAddress()`) and `userName`; the
   `TR_<table>_Audit` trigger of every table stamps them on each INSERT / UPDATE, so the IP is always written.
   A new table: include the six columns, then deploy (migration 999 runs last and gives it the trigger). Never call `Open()` on a
   connection from the factory during a request (it is already open).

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
| `GET api/Admin/getSequenceMaster?sequenceId=&centerId=&isActive=` (all optional; table `dbo.SequenceMaster`, migration 013; `ipAddress` not returned) | `dbo.usp_GetSequenceMaster` | `SequenceMasterQueryDto` -> `SequenceMasterDto` |
| `POST api/Admin/createUpdateSequenceMaster` (JSON body; `sequenceId` 0 = create, >0 = update; `centerId` must exist (400); `name` max 50 = the sequence type (`UHID` / `Bill` / `Receipt`), several per center allowed (migration 015); `prefix` max 10; separators `/`, `-` or empty; `fyFormatId` 0 none / 1 year / 2 session with `fyFormat` = the selected value (`2027` / `26-27`, checked against the id; migration 014 converts old patterns); `length` 4-10; `preview` max 50; `isActive` 1/0; sets createdBy/createdOn or modifiedBy/modifiedOn and the client `ipAddress`) | `dbo.usp_CreateUpdateSequenceMaster` | `CreateUpdateSequenceMasterDto` -> `SequenceSaveResultDto` (all in `Models/DTOs/SequenceMaster/SequenceMasterDtos.cs`) |
| `GET api/Admin/getSalesMaster?salesId=&centerId=&isActive=` (all optional; table `dbo.SalesMaster`, migration 016; `ipAddress` not returned) | `dbo.usp_GetSalesMaster` | `SalesMasterQueryDto` -> `SalesMasterDto` |
| `POST api/Admin/createUpdateSalesMaster` (JSON body; `salesId` 0 = create, >0 = update (404 unknown); `centerId` must exist (400); `salesCode` max 20, uppercased, unique per center (409); `salesName` max 100; `mobile` empty or 10 digits starting 6-9; `email` empty or valid, max 100, lowercased; `isMobileVerified` / `isEmailVerified` / `isActive` 1/0 (a verified flag is saved as 0 for an empty value); sets createdBy/createdOn or modifiedBy/modifiedOn and the client `ipAddress`) | `dbo.usp_CreateUpdateSalesMaster` | `CreateUpdateSalesMasterDto` -> `SalesSaveResultDto` (all in `Models/DTOs/SalesMaster/SalesMasterDtos.cs`) |
| `GET api/Admin/getPanelMaster?panelId=&centerId=&isActive=` (all optional; table `dbo.PanelMaster`, migration 017; `allowedPaymentModes` / `activeInCenters` are comma separated ids) | `dbo.usp_GetPanelMaster` | `PanelMasterQueryDto` -> `PanelMasterDto` |
| `POST api/Admin/createUpdatePanelMaster` (JSON body; `panelId` 0 = create, >0 = update (404 unknown); `centerId` must exist (400); `panelName` max 100 and `panelCode` max 20 (A-Z 0-9 - _, uppercased) each unique per center (409, message names the field); `rateListId` an existing active rate list (400), its name saved as `rateListName`; `allowedPaymentModes` PaymentModeMaster ids and `activeInCenters` CenterMaster ids as "1,2,3" (normalized, unknown id = 400); `isActive` 1/0; sets createdBy/createdOn or lastModifiedBy/lastModifiedOn) | `dbo.usp_CreateUpdatePanelMaster` | `CreateUpdatePanelMasterDto` -> `PanelSaveResultDto` (all in `Models/DTOs/PanelMaster/PanelMasterDtos.cs`) |
| `GET api/Admin/getCenterSetting?centerId=&centerSettingId=` (both optional; table `dbo.CenterSettingsMaster`, migration 018, one row per center; returns `settlementTypeName` from PickListMaster and `dealDocument` as a base64 data URL) | `dbo.usp_GetCenterSettingsMaster` | `CenterSettingsMasterQueryDto` -> `CenterSettingsMasterDto` |
| `POST api/Admin/createUpdateCenterSetting` (JSON body, matched by `centerId`: created the first time, updated after; `rateTypeId` = active panel of the center or in its `activeInCenters` (400), `ownerName` max 100, `panNo` empty or ABCDE1234F (uppercased; `isPanVerified` forced 0 without one), `salesExecutiveId` optional sales person of the center, `settlementTypeId` = PickListMaster `settlementType` id, amounts >= 0, `dealDocument` base64 data URL max ~10 MB (null = keep, "" = remove; needs `dealDocumentName`), uhid/bill/receipt sequence ids = the center's sequences of that name (400 each), `is*` flags 1/0; panel / sales / sequence names copied by the SP; sets createdBy/createdOn or modifiedBy/modifiedOn) | `dbo.usp_CreateUpdateCenterSettingsMaster` | `CreateUpdateCenterSettingsMasterDto` -> `CenterSettingsSaveResultDto` (all in `Models/DTOs/CenterSettingsMaster/CenterSettingsMasterDtos.cs`) |
| `GET api/Admin/getRoleMaster?roleId=&centerId=&isActive=` (all optional; table `dbo.RoleMaster`, migration 019; `centerId` matches the role's own center **or** one in `mappingCenters`) | `dbo.usp_GetRoleMaster` | `RoleMasterQueryDto` -> `RoleMasterDto` |
| `POST api/Admin/createUpdateRole` (JSON body; `roleId` 0 = create, >0 = update (404 unknown); `centerId` must exist (400), kept on update; `roleName` max 50, unique across roles (409); `mappingCenters` CenterMaster ids "1,4" (normalized, unknown = 400); `faIconId` an active `FaIconMaster` icon (400), its `faIconName` / `faIconClass` copied; `isActive` 1/0 (no separate status API); sets createdBy/createdOn or lastModifiedBy/lastModifiedOn) | `dbo.usp_CreateUpdateRoleMaster` | `CreateUpdateRoleMasterDto` -> `RoleSaveResultDto` |
| `GET api/Admin/getFaIconMaster?isActive=` (role icons; table `dbo.FaIconMaster`, migration 019, seeded with the 27 HIS role icons; `faIconClass` = the frontend's webp file name, no Font Awesome yet) | `dbo.usp_GetFaIconMaster` | `FaIconMasterQueryDto` -> `FaIconMasterDto` (all in `Models/DTOs/RoleMaster/RoleMasterDtos.cs`) |
| `GET api/Admin/getDoctorSpecializationMaster?specializationId=&isActive=` / `GET api/Admin/getDoctorDepartmentMaster?departmentId=&isActive=` (all optional; tables `dbo.DoctorSpecializationMaster` / `dbo.DoctorDepartmentMaster`, migration 020) | `dbo.usp_GetDoctorSpecializationMaster` / `dbo.usp_GetDoctorDepartmentMaster` | `DoctorSpecializationQueryDto` -> `DoctorSpecializationDto`, `DoctorDepartmentQueryDto` -> `DoctorDepartmentDto` |
| `POST api/Admin/createUpdateDoctorSpecialization` / `POST api/Admin/createUpdateDoctorDepartment` (JSON body; id 0 = create, >0 = update (404 unknown); name max 100, unique (409); `isActive` 1/0; sets createdBy/createdOn or lastModifiedBy/lastModifiedOn) | `dbo.usp_CreateUpdateDoctorSpecializationMaster` / `dbo.usp_CreateUpdateDoctorDepartmentMaster` | `CreateUpdateDoctorSpecializationDto` / `CreateUpdateDoctorDepartmentDto` (all in `Models/DTOs/DoctorMaster/DoctorOptionDtos.cs`) |
| `GET api/Admin/getSendReportCopyMaster?sendReportId=&isActive=` (all optional; Doctor Master "Send Report Copy Via"; table `dbo.SendReportCopyMaster`, migration 021) and `POST api/Admin/createUpdateSendReportCopy` (`sendReportId` 0 = create, >0 = update (404 unknown); `reportName` max 100, unique (409); `isActive` 1/0) | `dbo.usp_GetSendReportCopyMaster` / `dbo.usp_CreateUpdateSendReportCopyMaster` | `SendReportCopyQueryDto` -> `SendReportCopyDto`, `CreateUpdateSendReportCopyDto` (in `DoctorOptionDtos.cs`) |
| `GET api/Admin/getDoctorMaster?doctorId=&centerId=&isActive=` (all optional; table `dbo.DoctorMaster`, migration 022; `centerId` matches the doctor's own center **or** one in `activeInCenters`; no password hash returned) | `dbo.usp_GetDoctorMaster` | `DoctorMasterQueryDto` -> `DoctorMasterDto` |
| `POST api/Admin/createUpdateDoctorMaster` (JSON body; `doctorId` 0 = create, >0 = update (404); `centerId` kept on update; `titleId` title pick list, `gender` gender pick-list value, `specializationId` / `departmentId` their masters (names copied), `sendReportCopyVia` / `activeInCenters` id lists (normalized), unknown = 400; `contact` required; `doctorName` + `contact` unique within the doctor's own center (409); photo / signature base64; `isCreateLogin` 1 needs `userName` (unique among doctors and users, 409) and a password unless one is saved; password hashed with `PasswordHasher` (PBKDF2), empty on update = keep; also the Activate / Deactivate call). The SPs need `QUOTED_IDENTIFIER ON` (filtered index): deploy with `sqlcmd -I` | `dbo.usp_CreateUpdateDoctorMaster` | `CreateUpdateDoctorMasterDto` -> `DoctorSaveResultDto` (in `Models/DTOs/DoctorMaster/DoctorMasterDtos.cs`) |
| `GET api/Admin/getProMaster?proId=&centerId=&isActive=` (all optional; table `dbo.ProMaster`, migration 023) and `POST api/Admin/createUpdateProMaster` (`proId` 0 = create, >0 = update (404; keeps its center); `centerId` must exist (400); `proName` max 100, unique within the center (409); `contact` required, 10 digits; `isActive` 1/0) | `dbo.usp_GetProMaster` / `dbo.usp_CreateUpdateProMaster` | `ProMasterQueryDto` -> `ProMasterDto`, `CreateUpdateProMasterDto` -> `ProSaveResultDto` (in `Models/DTOs/ProMaster/ProMasterDtos.cs`) |
| `GET api/Admin/getReferDoctorMaster?referDoctorId=&centerId=&isActive=` (all optional; table `dbo.ReferDoctorMaster`, migration 024) and `POST api/Admin/createUpdateReferDoctorMaster` (`referDoctorId` 0 = create, >0 = update (404; keeps its center); `centerId` must exist, `titleId` a title pick-list id, `proId` (optional) a PRO of the same center, else 400; names copied; `contact` optional, 10 digits; `doctorName` + `contact` unique within the center (409, no contact counts as a value); `isActive` 1/0, no status API) | `dbo.usp_GetReferDoctorMaster` / `dbo.usp_CreateUpdateReferDoctorMaster` | `ReferDoctorMasterQueryDto` -> `ReferDoctorMasterDto`, `CreateUpdateReferDoctorMasterDto` -> `ReferDoctorSaveResultDto` (in `Models/DTOs/ReferDoctorMaster/ReferDoctorMasterDtos.cs`) |
| `GET api/Admin/getUserGroupMaster?groupId=&centerId=&isActive=` (all optional; tables `dbo.UserGroupMaster` + `dbo.UserGroupUserMapping`, migration 025; `mappedUserIds` = the group's users "1,4") and `POST api/Admin/createUpdateUserGroup` (`groupId` 0 = create, >0 = update (404; keeps its center); `centerId` must exist (400); `groupName` max 50, unique within the center (409); `isActive` 1/0, no status API) | `dbo.usp_GetUserGroupMaster` / `dbo.usp_CreateUpdateUserGroupMaster` | `UserGroupMasterQueryDto` -> `UserGroupMasterDto`, `CreateUpdateUserGroupDto` -> `UserGroupSaveResultDto` |
| `POST api/Admin/saveUserGroupMapping` (`{ groupId, userIds: "1,4" }`: replaces the group's users, "" = none; unknown group 404, unknown user 400; updates the group's lastModifiedBy/On) | `dbo.usp_SaveUserGroupMapping` | `SaveUserGroupMappingDto` -> `UserGroupMappingResultDto` (all in `Models/DTOs/UserGroupMaster/UserGroupMasterDtos.cs`) |
| Navigation Pane (as in HIS; tables `dbo.NavigationIconMaster`, `dbo.NavigationTabMaster`, `dbo.NavigationSubMenuMaster`, `dbo.RoleMenuMapping`, `dbo.UserFavoriteSubMenu`, migration 032, seeded with the app's menus; Admin mapped to every page): `GET api/Admin/getFaIconList?isActive=`, `GET getNavigationTabMaster?tabId=&isActive=`, `POST createUpdateNavigationTabMaster` (`tabId` 0 = create as last tab; `tabName` max 30 unique (409); `faIconId` active icon (400)), `GET getNavigationSubMenuMaster?subMenuId=&tabId=&isActive=`, `POST createUpdateNavigationSubMenuMaster` (`subMenuId` 0 = create as last of its tab; name unique in the tab (409), `url` = the page route the browser shows, e.g. `/centerMaster` (starts with /; unique 409; migration 034 converted the old `Tab/SubMenu` urls)), `PATCH updateNavigationTabSequenceNo { tabIds }`, `PATCH updateNavigationSubMenuSequenceNo { tabId, subMenuIds }`, `GET getRoleWiseMenuMapping?centerId=&roleId=`, `POST saveUpdateRoleWiseMenuMapping { centerId, roleId, subMenuIds }` | `usp_GetFaIconList`, `usp_GetNavigationTabMaster`, `usp_CreateUpdateNavigationTabMaster`, `usp_GetNavigationSubMenuMaster`, `usp_CreateUpdateNavigationSubMenuMaster`, `usp_UpdateNavigationTabSequenceNo`, `usp_UpdateNavigationSubMenuSequenceNo`, `usp_GetRoleWiseMenuMapping`, `usp_SaveRoleWiseMenuMapping` | `Models/DTOs/Navigation/NavigationDtos.cs`, `NavigationRepository` / `NavigationService` |
| Sidebar and Quick Links: `GET api/User/getUserTabAndSubMenuMapping?centerId=&roleId=` (tabs, subMenus, favoriteSubMenus of the token's user: role Page Mapping pages that are granted in user / group Page Access; empty when the role is not the user's; migration 035 seeded Page Access with each user's role pages) and `POST api/User/saveRoleWiseUserFavoriteSubMenu { centerId, roleId, subMenuIds }` (in order, at most 5, pages of the user's sidebar, 400 otherwise) | `usp_GetUserTabAndSubMenuMapping` (3 result sets), `usp_SaveUserFavoriteSubMenu`; functions `fn_UserCenterGroups`, `fn_UserCenterRoles`, `fn_UserNavigationPages` | `UserNavigationQueryDto` -> `UserNavigationDto`, `SaveFavoriteSubMenuDto` |
| User Authorization (as in HIS; tables `dbo.UserRoleMapping`, `dbo.UserMenuMapping`, `dbo.UserRightMaster`, `dbo.UserRightMapping`, migration 033, existing users keep their roles): `GET api/Admin/getUserRightMaster?isActive=`, `GET getUserAuthorization?section=&centerId=&typeId=&targetId=&roleId=` (section roles / pageAccess / userRights; typeId 1 user, 2 group; roleId 0 = every role) and `POST saveUserAuthorization` (same + `itemIds`, replaces; 400 unknown center / target / role / item). `getUserRoles` now returns only the roles granted here | `usp_GetUserRightMaster`, `usp_GetUserAuthorization`, `usp_SaveUserAuthorization`, `usp_GetUserRoles` | `Models/DTOs/UserAuthorization/UserAuthorizationDtos.cs`, `UserAuthorizationRepository` / `UserAuthorizationService` |
| Lab Master (`LabController`, `[Authorize]`; tables `dbo.SampleContainerColorMaster`, `dbo.SampleTypeMaster`, `dbo.LabOptionMaster`, `dbo.InvestigationMaster`, `dbo.InvestigationCommentMaster`, migration 037, shared by every center): `GET api/Lab/getSampleContainerColorMaster?isActive=`, `GET getSampleTypeMaster?id=&isActive=`, `POST createUpdateSampleTypeMaster` (name unique 409, active colour 400), `GET getLabOptionMaster?optionType=&id=&isActive=` (testMethod / sampleRejection / sampleRemark), `POST createUpdateLabOptionMaster` (name unique per type 409; update keeps its type), `GET getInvestigationMaster?isActive=`, `GET getInvestigationCommentMaster?id=&investigationId=&isActive=`, `POST createUpdateInvestigationComment` (investigation must exist 400; commentName unique per investigation 409). No status API | `usp_GetSampleContainerColorMaster`, `usp_GetSampleTypeMaster`, `usp_CreateUpdateSampleTypeMaster`, `usp_GetLabOptionMaster`, `usp_CreateUpdateLabOptionMaster`, `usp_GetInvestigationMaster`, `usp_GetInvestigationCommentMaster`, `usp_CreateUpdateInvestigationCommentMaster` | `Models/DTOs/LabMaster/LabMasterDtos.cs`, `LabMasterRepository` / `LabMasterService` |
| Print Settings (`LabController`; tables `dbo.PrintHeaderFooterMaster`, `dbo.PrintSequenceMapping`, `dbo.DoctorSignatureMaster`, `dbo.LetterHeadMaster`, `dbo.ReportFooterRemarkMaster`, `dbo.NablLogoMapping`, `dbo.LabReportPrintSettingMaster`, migration 038; centerId / roleId 0 = Default, checked by the SPs): `GET/POST api/Lab/getPrintHeaderFooter` / `savePrintHeaderFooter`, `getPrintSequenceMapping` / `savePrintSequenceMapping`, `getDoctorSignatureMaster` / `saveDoctorSignature`, `getLetterHeadMaster` / `saveLetterHead`, `getReportFooterRemarkMaster` / `saveReportFooterRemark`, `getNablLogoMapping` / `saveNablLogoMapping`, `getLabReportPrintSetting` / `saveLabReportPrintSetting` (JSON of overrides), `DELETE deletePrintSetting?kind=&id=`. Save SPs return (Result, Id): 1 created, 2 updated, -1 404, -2 409, other 400 | `usp_GetPrintHeaderFooter`, `usp_SavePrintHeaderFooter`, `usp_GetPrintSequenceMapping`, `usp_SavePrintSequenceMapping`, `usp_GetDoctorSignatureMaster`, `usp_SaveDoctorSignature`, `usp_GetLetterHeadMaster`, `usp_SaveLetterHead`, `usp_GetReportFooterRemarkMaster`, `usp_SaveReportFooterRemark`, `usp_GetNablLogoMapping`, `usp_SaveNablLogoMapping`, `usp_GetLabReportPrintSetting`, `usp_SaveLabReportPrintSetting`, `usp_DeletePrintSetting` | `Models/DTOs/PrintSettings/PrintSettingsDtos.cs`, `PrintSettingsRepository` / `PrintSettingsService` |
| `POST api/Lab/uploadEditorImage` (multipart `file`; PNG / JPG / GIF / WebP ≤ 5 MB, checked by its first bytes, SVG refused; 400 otherwise): saved as `wwwroot/uploads/editor/yyyy/MM/<guid>.<ext>` (served by `UseStaticFiles`, public) and recorded in `dbo.EditorImageMaster` (migration 039); `data.url` = absolute URL the CKEditor fields put in their HTML | `usp_SaveEditorImage` | `IEditorImageService` / `EditorImageService` |
| Center Configuration (tables `dbo.CenterConfigurationMaster` one per center, `dbo.CenterWorkingHourMaster` one per center + weekday, migration 040): `GET api/Admin/getCenterConfiguration?centerId=` (data null = nothing saved), `POST saveCenterConfiguration` (GSTIN, max discount, flags 1/0, alert mobile, watermark, footer note, `workingHours` dayOfWeek 1 = Monday, HH:mm; 400 unknown center / bad hours), `POST saveCenterUserMapping { centerId, userIds }` (rewrites `UserMaster.activeInCenters`; 400 unknown center / user). Rate type, owner, PAN, amounts, sequences and access flags stay in Center Settings | `usp_GetCenterConfiguration` (2 result sets), `usp_SaveCenterConfiguration`, `usp_SaveCenterUserMapping` | `Models/DTOs/CenterConfiguration/CenterConfigurationDtos.cs`, `CenterConfigurationRepository` / `CenterConfigurationService` |
| `GET api/Admin/getDiscountApprovalMaster?discountApprovalId=&centerId=&isActive=` (all optional; `centerId` = approvals mapped to that center; rows carry `centerIds` (array) and `centerNames`; tables `dbo.DiscountApprovalMaster` + `dbo.DiscountApprovalCenterMapping`, migration 031) and `POST api/Admin/createUpdateDiscountApprovalMaster` (`discountApprovalId` 0 = create, >0 = update (404); `discountApprovalName` max 100, unique (409); `centerIds` int array, at least one existing center (400), replaces the mapping; `isActive` 1/0 from the form's Status field, no status API) | `dbo.usp_GetDiscountApprovalMaster` / `dbo.usp_CreateUpdateDiscountApprovalMaster` | `DiscountApprovalMasterQueryDto` -> `DiscountApprovalMasterDto`, `CreateUpdateDiscountApprovalMasterDto` -> `DiscountApprovalSaveResultDto` (in `Models/DTOs/DiscountApprovalMaster/DiscountApprovalMasterDtos.cs`) |
| `GET api/Admin/getReferLabMaster?referLabId=&centerId=&isActive=` (all optional; table `dbo.ReferLabMaster`, migration 026) and `POST api/Admin/createUpdateReferLabMaster` (`referLabId` 0 = create, >0 = update (404; keeps its center); `centerId` must exist (400); `referLabName` max 150, unique within the center (409); `contactNumber` optional 10 digit mobile; `isActive` 1/0 from the form's Status field, no status API) | `dbo.usp_GetReferLabMaster` / `dbo.usp_CreateUpdateReferLabMaster` | `ReferLabMasterQueryDto` -> `ReferLabMasterDto`, `CreateUpdateReferLabMasterDto` -> `ReferLabSaveResultDto` (in `Models/DTOs/ReferLabMaster/ReferLabMasterDtos.cs`) |
| `GET api/Admin/getFieldBoyMaster?fieldBoyId=&centerId=&isActive=` (all optional; table `dbo.FieldBoyMaster`, migration 027; no ipAddress returned; `shiftStart`/`shiftEnd` joined) and `POST api/Admin/createUpdateFieldBoyMaster` (same rules as Sales Master: `fieldBoyId` 0 = create, >0 = update (404); `centerId` must exist (400), may change on update; `fieldBoyCode` unique per center (409); `mobile` required; email / vehicle optional; `is*Verified` saved as 0 for an empty value; `servicePincodes` 6 digit list (normalized); `shiftId` must exist (400); client IP saved) | `dbo.usp_GetFieldBoyMaster` / `dbo.usp_CreateUpdateFieldBoyMaster` | `FieldBoyMasterQueryDto` -> `FieldBoyMasterDto`, `CreateUpdateFieldBoyMasterDto` -> `FieldBoySaveResultDto` |
| `GET api/Admin/getFieldBoyShiftMaster?shiftId=&isActive=` and `POST api/Admin/createUpdateFieldBoyShift` (table `dbo.FieldBoyShiftMaster`, shared by every center; times "HH:mm"; `shiftId` 0 = create, >0 = update (404); start = end 400; duplicate start-end pair 409) | `dbo.usp_GetFieldBoyShiftMaster` / `dbo.usp_CreateUpdateFieldBoyShiftMaster` | `FieldBoyShiftQueryDto` -> `FieldBoyShiftDto`, `CreateUpdateFieldBoyShiftDto` -> `FieldBoyShiftSaveResultDto` (all in `Models/DTOs/FieldBoyMaster/FieldBoyMasterDtos.cs`) |
| `GET api/Admin/getCollectionAreaMaster?areaId=&centerId=&isActive=` (all optional; table `dbo.CollectionAreaMaster`, migration 028; `slotStart`/`slotEnd` joined) and `POST api/Admin/createUpdateCollectionArea` (`areaId` 0 = create, >0 = update (404); `centerId` must exist (400), may change on update; `pincode` 6 digits + `areaName` unique within the center (409); `slotId` must be a slot of that center (400); `maxBookingsPerSlot` 1-99; `homeVisitCharge` rupees) | `dbo.usp_GetCollectionAreaMaster` / `dbo.usp_CreateUpdateCollectionAreaMaster` | `CollectionAreaQueryDto` -> `CollectionAreaDto`, `CreateUpdateCollectionAreaDto` -> `CollectionAreaSaveResultDto` |
| `GET api/Admin/getCollectionSlotMaster?slotId=&centerId=&isActive=` and `POST api/Admin/createUpdateCollectionSlot` (table `dbo.CollectionSlotMaster`, per center; times "HH:mm"; `slotId` 0 = create, >0 = update (404; keeps its center); bad center / start = end 400; duplicate start-end pair in the center 409) | `dbo.usp_GetCollectionSlotMaster` / `dbo.usp_CreateUpdateCollectionSlotMaster` | `CollectionSlotQueryDto` -> `CollectionSlotDto`, `CreateUpdateCollectionSlotDto` -> `CollectionSlotSaveResultDto` (all in `Models/DTOs/CollectionAreaMaster/CollectionAreaMasterDtos.cs`) |
| `GET api/Admin/getDepartmentMaster?departmentId=&isActive=` and `POST api/Admin/createUpdateDepartmentMaster` (table `dbo.DepartmentMaster`, migration 029, seeded by 030; shared by every center; `departmentId` 0 = create, >0 = update (404); `departmentName` and `departmentCode` unique (409, code upper-cased); `reportFormatId` / `headId` must be `DepartmentOptionMaster` options of that type (400), names copied) | `dbo.usp_GetDepartmentMaster` / `dbo.usp_CreateUpdateDepartmentMaster` | `DepartmentMasterQueryDto` -> `DepartmentMasterDto`, `CreateUpdateDepartmentMasterDto` -> `DepartmentSaveResultDto` |
| `GET api/Admin/getDepartmentOptionMaster?optionId=&optionType=&isActive=` and `POST api/Admin/createUpdateDepartmentOption` (table `dbo.DepartmentOptionMaster`; `optionType` 'reportFormat' / 'head'; name unique per type (409); `optionId` >0 renames (type kept) and copies the new name to the departments using it) | `dbo.usp_GetDepartmentOptionMaster` / `dbo.usp_CreateUpdateDepartmentOptionMaster` | `DepartmentOptionQueryDto` -> `DepartmentOptionDto`, `CreateUpdateDepartmentOptionDto` -> `DepartmentOptionSaveResultDto` (all in `Models/DTOs/DepartmentMaster/DepartmentMasterDtos.cs`) |
| `QUERY api/Admin/searchDepartmentMaster` / `searchDoctorMaster` / `searchReferDoctorMaster` / `searchRoleMaster` / `searchUserGroupMaster` (filters in the JSON body, all optional, empty body = everything; `fromDate`/`toDate` on createdOn, both days included; text = contains via `SqlSearch.Like` (wildcards escaped), the rest exact; DTOs derive from `CreatedOnSearchDto` in `Data/SqlSearch.cs`; rows = the get endpoint's shape) | `dbo.usp_Search…Master` | `Search…MasterQueryDto` -> the master's row DTO |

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
| `GET api/User/getUserRoles?centerId=` (Bearer) | Header role picker: the branch's **active** roles (created in it or in `mappingCenters`); no favourite roles | `usp_GetUserRoles` |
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
