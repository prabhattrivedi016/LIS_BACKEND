using LisBackend.Models.DTOs.Login;

namespace LisBackend.Services.Interfaces;

/// <summary>
/// Login flow (api/User):
///   1. getLoginBranches(userName, password)  -> branches, loginType, isMultiLogin, activeSessions
///      isMultiLogin = 0 and activeSessions not empty -> the user chooses forceLogout(userName, password)
///   2. sendLoginOtp(..., centerId)            -> only for loginType = withOTP: SMS to the registered mobile
///   3. login(..., centerId, otp?, location)  -> session in LoginHistoryMaster + tokens
///      isMultiLogin = 0 and still logged in elsewhere -> ActiveSessionExists (409), never an automatic logout
///   refreshToken / logout keep or end the session.
/// Every step re-checks the user name and password, so no step can be skipped.
/// </summary>
public interface ILoginService
{
    Task<LoginOutcome<LoginBranchesResultDto>> GetLoginBranchesAsync(LoginCredentialsDto request);

    /// <summary>The user chose "Force logout": ends all their live sessions (user name + password checked).</summary>
    Task<LoginOutcome<ForceLogoutResultDto>> ForceLogoutAsync(LoginCredentialsDto request);

    Task<LoginOutcome<SendLoginOtpResultDto>> SendLoginOtpAsync(SendLoginOtpRequestDto request);

    Task<LoginOutcome<LoginResultDto>> LoginAsync(LoginRequestDto request, string? ipAddress, string? userAgent);

    Task<LoginOutcome<LoginResultDto>> RefreshTokenAsync(RefreshTokenRequestDto request);

    /// <summary>Ends the live session with this sessionId that belongs to this user (both from the access token).</summary>
    Task<LoginOutcome<object>> LogoutAsync(Guid sessionId, int userId);

    /// <summary>Used by JWT validation: false = the token's session is logged out or not this user's.</summary>
    Task<bool> IsSessionActiveAsync(Guid sessionId, int userId);
}
