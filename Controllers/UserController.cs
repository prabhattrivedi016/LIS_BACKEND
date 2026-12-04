using LisBackend.Extensions;
using LisBackend.Models.Common;
using LisBackend.Models.DTOs.Login;
using LisBackend.Models.DTOs.Navigation;
using LisBackend.Models.DTOs.RoleMaster;
using LisBackend.Services;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LisBackend.Controllers;

/// <summary>
/// Login flow:
///   1. POST getLoginBranches  { userName, password }               -> branches, loginType, isMultiLogin, activeSessions
///      isMultiLogin = 0 + activeSessions -> UI: "already logged in on another device"
///      -> POST forceLogout { userName, password } (only when the user chooses it), then continue
///   2. POST sendLoginOtp      { userName, password, centerId }     -> only when isOtpRequired
///   3. POST userLogin         { userName, password, centerId, otp?, latitude?, longitude?, location? }
///        409 = single-login user still logged in elsewhere (never logged out automatically)
///   POST refreshToken { sessionId, refreshToken } / POST userLogout (Bearer token)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ILoginService _loginService;
    private readonly IRoleMasterService _roleService;
    private readonly INavigationService _navigationService;

    public UserController(
        ILoginService loginService, IRoleMasterService roleService, INavigationService navigationService)
    {
        _loginService = loginService;
        _roleService = roleService;
        _navigationService = navigationService;
    }



    /// <summary>
    /// Step 1: checks user name + password (dbo.usp_GetUserForLogin) and returns the branches the user
    /// is active in (dbo.usp_GetUserLoginBranches), the login type (withoutOTP / withOTP) and isMultiLogin.
    /// 401 wrong user name or password, 403 user inactive or not active in any branch.
    /// </summary>
    [HttpPost("getLoginBranches")]
    [EnableRateLimiting(RateLimitingExtensions.StrictPolicy)]
    public async Task<IActionResult> GetLoginBranches([FromBody] LoginCredentialsDto request) =>
        ToResponse(await _loginService.GetLoginBranchesAsync(request));

    /// <summary>
    /// The user chose "Force logout" on the login page (single-login user logged in elsewhere):
    /// checks user name + password and ends ALL the user's live sessions (dbo.usp_ForceLogoutUserSessions,
    /// logoutType 'Forced'); their tokens stop working at once. Then the UI continues with the OTP / login.
    /// </summary>
    [HttpPost("forceLogout")]
    [EnableRateLimiting(RateLimitingExtensions.StrictPolicy)]
    public async Task<IActionResult> ForceLogout([FromBody] LoginCredentialsDto request) =>
        ToResponse(await _loginService.ForceLogoutAsync(request));

    /// <summary>
    /// Step 2 (loginType = withOTP only): sends a 6-digit OTP to the registered mobile number by SMS
    /// (dbo.usp_CreateLoginOtp). Valid for LoginOtp:ExpiresInSeconds; 429 when asked again too soon.
    /// </summary>
    [HttpPost("sendLoginOtp")]
    [EnableRateLimiting(RateLimitingExtensions.StrictPolicy)]
    public async Task<IActionResult> SendLoginOtp([FromBody] SendLoginOtpRequestDto request) =>
        ToResponse(await _loginService.SendLoginOtpAsync(request));

    /// <summary>
    /// Step 3: logs in to the chosen branch. Checks the OTP for withOTP users (dbo.usp_VerifyLoginOtp),
    /// then creates the session in LoginHistoryMaster (dbo.usp_CreateLoginSession) with the location sent.
    /// isMultiLogin = 0 and still logged in elsewhere: 409 with data.activeSessions (checked before the OTP,
    /// so it is not used up) — nothing is logged out here; the user must call forceLogout first.
    /// The client IP (RemoteIpAddress) and user agent are stored with the session.
    /// Returns userId, userName, centerId, sessionId, accessToken (+ expiry), refreshToken, tokenType, contact info.
    /// </summary>
    [HttpPost("userLogin")]
    [EnableRateLimiting(RateLimitingExtensions.StrictPolicy)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request) =>
        ToResponse(await _loginService.LoginAsync(
            request,
            HttpContext.GetClientIpAddress(),
            Request.Headers.UserAgent.ToString()));

    /// <summary>
    /// New access token + rotated refresh token for a live session (dbo.usp_RefreshLoginSession).
    /// 401 when the session was logged out (also by a forced logout) or the refresh token is wrong / expired.
    /// </summary>
    [HttpPost("refreshToken")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request) =>
        ToResponse(await _loginService.RefreshTokenAsync(request));

    /// <summary>
    /// Logs out the Bearer token's session (dbo.usp_LogoutLoginSession): sessionId (sid claim) and
    /// userId (userId claim) both come from the token, and only a live session of that user is ended,
    /// so nobody can log out another user's session. Uses IX_LoginHistoryMaster_sessionId_userId.
    /// </summary>
    [Authorize]
    [HttpPost("userLogout")]
    public async Task<IActionResult> Logout()
    {
        if (!Guid.TryParse(User.FindFirst(TokenService.SessionIdClaim)?.Value, out var sessionId)
            || !int.TryParse(User.FindFirst(TokenService.UserIdClaim)?.Value, out var userId))
            return Unauthorized(ApiResponse<object>.Fail("The access token has no session or user."));

        return ToResponse(await _loginService.LogoutAsync(sessionId, userId));
    }

    private IActionResult ToResponse<T>(LoginOutcome<T> outcome)
    {
        if (outcome.IsSuccess)
            return Ok(ApiResponse<T>.Ok(outcome.Data, outcome.Message));

        var body = ApiResponse<object>.Fail(outcome.Message, outcome.FailureData);
        var status = outcome.Status switch
        {
            LoginStatus.InvalidCredentials or LoginStatus.OtpInvalid or LoginStatus.OtpExpired
                or LoginStatus.OtpTooManyAttempts or LoginStatus.SessionEnded
                or LoginStatus.RefreshTokenInvalid => StatusCodes.Status401Unauthorized,
            LoginStatus.UserInactive or LoginStatus.NoBranches
                or LoginStatus.BranchNotAllowed => StatusCodes.Status403Forbidden,
            LoginStatus.ActiveSessionExists => StatusCodes.Status409Conflict,
            LoginStatus.OtpResendTooSoon => StatusCodes.Status429TooManyRequests,
            LoginStatus.SmsFailed => StatusCodes.Status502BadGateway,
            _ => StatusCodes.Status400BadRequest
        };
        return StatusCode(status, body);
    }

    /// <summary>
    /// Header role picker: the roles the logged-in user (Bearer token) can pick in a branch, using
    /// dbo.usp_GetUserRoles — the branch's active roles (created in it or with it in mappingCenters) that
    /// User Authorization > Roles grants to the user or to one of the user's groups in the branch.
    /// faIconClass = the icon's image file.
    /// </summary>
    [Authorize]
    [HttpGet("getUserRoles")]
    public async Task<IActionResult> GetUserRoles([FromQuery] UserRolesQueryDto query)
    {
        var roles = (await _roleService.GetUserRolesAsync(query.CenterId!.Value))?.ToList();

        if (roles is null)
            return Unauthorized(ApiResponse<object>.Fail("No user in the access token. Please log in again."));

        return Ok(ApiResponse<IEnumerable<UserRoleDto>>.Ok(roles, $"{roles.Count} role(s) found."));
    }

    /// <summary>
    /// The logged-in user's sidebar for a branch and role (as in HIS), using dbo.usp_GetUserTabAndSubMenuMapping:
    /// tabs (Tab Ordering order), subMenus (SubMenu Ordering order) and favoriteSubMenus (Quick Links).
    /// Pages = the role's Page Mapping plus the user's / groups' Page Access; empty when the role is not one
    /// of the user's roles in the branch.
    /// </summary>
    [Authorize]
    [HttpGet("getUserTabAndSubMenuMapping")]
    public async Task<IActionResult> GetUserTabAndSubMenuMapping([FromQuery] UserNavigationQueryDto query)
    {
        var navigation = await _navigationService.GetUserNavigationAsync(query);

        if (navigation is null)
            return Unauthorized(ApiResponse<object>.Fail("No user in the access token. Please log in again."));

        return Ok(ApiResponse<UserNavigationDto>.Ok(navigation,
            $"{navigation.Tabs.Count} tab(s), {navigation.SubMenus.Count} page(s) found."));
    }

    /// <summary>
    /// Saves the logged-in user's Quick Links for a branch and role using dbo.usp_SaveUserFavoriteSubMenu.
    /// subMenuIds = the Quick Links in order (at most 5, 400 otherwise; empty = none); each must be a page
    /// of the user's sidebar (400).
    /// </summary>
    [Authorize]
    [HttpPost("saveRoleWiseUserFavoriteSubMenu")]
    public async Task<IActionResult> SaveRoleWiseUserFavoriteSubMenu([FromBody] SaveFavoriteSubMenuDto request)
    {
        var result = await _navigationService.SaveFavoriteSubMenusAsync(request);

        return result switch
        {
            null => Unauthorized(ApiResponse<object>.Fail("No user in the access token. Please log in again.")),
            FavoriteSubMenuSaveStatus.Saved => Ok(ApiResponse<object>.Ok(null, "Quick links saved successfully.")),
            FavoriteSubMenuSaveStatus.TooMany => BadRequest(ApiResponse<object>.Fail("At most 5 Quick Links can be marked.")),
            FavoriteSubMenuSaveStatus.RoleNotAllowed => BadRequest(ApiResponse<object>.Fail($"Role {request.RoleId} is not one of your roles in this center.")),
            _ => BadRequest(ApiResponse<object>.Fail("subMenuIds has a page that is not in your navigation."))
        };
    }
}
