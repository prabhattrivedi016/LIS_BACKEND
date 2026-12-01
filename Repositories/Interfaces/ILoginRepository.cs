using LisBackend.Models.DTOs.Login;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Login: users, branches, OTPs and sessions (dbo.LoginHistoryMaster / dbo.LoginOtpMaster).</summary>
public interface ILoginRepository
{
    /// <summary>Runs dbo.usp_GetUserForLogin. Null when the user name does not exist.</summary>
    Task<LoginUserRecord?> GetUserForLoginAsync(string userName);

    /// <summary>Runs dbo.usp_GetUserLoginBranches: the user's active centers.</summary>
    Task<IEnumerable<LoginBranchDto>> GetUserLoginBranchesAsync(int userId);

    /// <summary>Runs dbo.usp_CreateLoginOtp.</summary>
    Task<CreateLoginOtpResult> CreateLoginOtpAsync(
        int userId, int centerId, string contact, string otpHash, int expiresInSeconds, int resendAfterSeconds);

    /// <summary>Runs dbo.usp_VerifyLoginOtp.</summary>
    Task<OtpVerifyStatus> VerifyLoginOtpAsync(int userId, int centerId, string otpHash, int maxAttempts);

    /// <summary>Runs dbo.usp_GetActiveLoginSessions: the user's live sessions.</summary>
    Task<IEnumerable<ActiveLoginSessionDto>> GetActiveLoginSessionsAsync(int userId);

    /// <summary>Runs dbo.usp_ForceLogoutUserSessions. Returns how many sessions were ended.</summary>
    Task<int> ForceLogoutUserSessionsAsync(int userId);

    /// <summary>Runs dbo.usp_CreateLoginSession.</summary>
    Task<CreateLoginSessionResult> CreateLoginSessionAsync(CreateLoginSessionCommand command);

    /// <summary>Runs dbo.usp_RefreshLoginSession.</summary>
    Task<RefreshLoginSessionResult> RefreshLoginSessionAsync(
        Guid sessionId, string refreshTokenHash, string newRefreshTokenHash, int refreshTokenDays);

    /// <summary>Runs dbo.usp_LogoutLoginSession. False when that user has no live session with that id.</summary>
    Task<bool> LogoutLoginSessionAsync(Guid sessionId, int userId, string logoutType);

    /// <summary>Runs dbo.usp_IsLoginSessionActive.</summary>
    Task<bool> IsLoginSessionActiveAsync(Guid sessionId, int userId);
}
