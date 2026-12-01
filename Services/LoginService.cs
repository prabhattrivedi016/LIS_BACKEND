using System.Security.Cryptography;
using LisBackend.Models.Common;
using LisBackend.Models.DTOs.Login;
using LisBackend.Models.Entities;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace LisBackend.Services;

public class LoginService : ILoginService
{
    /// <summary>PickListMaster value (loginType) of users who must enter an OTP.</summary>
    private const string WithOtpLoginType = "withOTP";

    // Same hasher (and dummy user) as UserMasterService, which created the hashes.
    private static readonly PasswordHasher<UserMaster> _hasher = new();
    private static readonly UserMaster _hashUser = new();
    // Verified when the user name does not exist, so both cases take the same time.
    private static readonly string _dummyHash = _hasher.HashPassword(_hashUser, Guid.NewGuid().ToString());

    private readonly ILoginRepository _repository;
    private readonly ITokenService _tokens;
    private readonly ISmsSender _sms;
    private readonly SmsSettings _smsSettings;
    private readonly LoginOtpSettings _otpSettings;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<LoginService> _logger;

    public LoginService(
        ILoginRepository repository,
        ITokenService tokens,
        ISmsSender sms,
        IOptions<SmsSettings> smsSettings,
        IOptions<LoginOtpSettings> otpSettings,
        IHostEnvironment environment,
        ILogger<LoginService> logger)
    {
        _repository = repository;
        _tokens = tokens;
        _sms = sms;
        _smsSettings = smsSettings.Value;
        _otpSettings = otpSettings.Value;
        _environment = environment;
        _logger = logger;
    }

    // ---------- step 1 ----------

    public async Task<LoginOutcome<LoginBranchesResultDto>> GetLoginBranchesAsync(LoginCredentialsDto request)
    {
        var (user, failure) = await CheckCredentialsAsync(request);
        if (user is null) return LoginOutcome<LoginBranchesResultDto>.Fail(failure!.Value.Status, failure.Value.Message);

        var branches = (await _repository.GetUserLoginBranchesAsync(user.UserId)).ToList();
        if (branches.Count == 0)
            return LoginOutcome<LoginBranchesResultDto>.Fail(LoginStatus.NoBranches,
                "You are not active in any branch. Contact the administrator.");

        return LoginOutcome<LoginBranchesResultDto>.Ok(new LoginBranchesResultDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            Name = user.Name,
            LoginType = user.LoginType,
            LoginTypeName = user.LoginTypeName,
            IsOtpRequired = IsOtpUser(user),
            IsMultiLogin = user.IsMultiLogin,
            MaskedContact = MaskContact(user.Contact),
            Branches = branches,
            // single-login user still logged in elsewhere: the UI offers "Force logout" first
            ActiveSessions = user.IsMultiLogin == 1
                ? []
                : (await _repository.GetActiveLoginSessionsAsync(user.UserId)).ToList()
        }, $"{branches.Count} branch(es) found.");
    }

    // ---------- force logout (chosen by the user) ----------

    public async Task<LoginOutcome<ForceLogoutResultDto>> ForceLogoutAsync(LoginCredentialsDto request)
    {
        var (user, failure) = await CheckCredentialsAsync(request);
        if (user is null) return LoginOutcome<ForceLogoutResultDto>.Fail(failure!.Value.Status, failure.Value.Message);

        var count = await _repository.ForceLogoutUserSessionsAsync(user.UserId);
        return LoginOutcome<ForceLogoutResultDto>.Ok(
            new ForceLogoutResultDto { ForcedLogoutCount = count },
            count > 0
                ? $"Logged out from {count} other device(s). Continue to log in."
                : "No other device was logged in.");
    }

    // ---------- step 2 (withOTP only) ----------

    public async Task<LoginOutcome<SendLoginOtpResultDto>> SendLoginOtpAsync(SendLoginOtpRequestDto request)
    {
        var (user, failure) = await CheckUserAndBranchAsync(request, request.CenterId!.Value);
        if (user is null) return LoginOutcome<SendLoginOtpResultDto>.Fail(failure!.Value.Status, failure.Value.Message);

        if (!IsOtpUser(user))
            return LoginOutcome<SendLoginOtpResultDto>.Fail(LoginStatus.OtpNotRequired,
                "This user logs in without an OTP.");

        if (string.IsNullOrWhiteSpace(user.Contact))
            return LoginOutcome<SendLoginOtpResultDto>.Fail(LoginStatus.NoContact,
                "No mobile number is registered for this user. Contact the administrator.");

        var otp = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var saved = await _repository.CreateLoginOtpAsync(
            user.UserId, request.CenterId.Value, user.Contact, OtpHash(user.UserId, otp),
            _otpSettings.ExpiresInSeconds, _otpSettings.ResendAfterSeconds);

        if (saved.Result != 1)
            return LoginOutcome<SendLoginOtpResultDto>.Fail(LoginStatus.OtpResendTooSoon,
                $"Please wait {saved.RetryAfterSeconds} seconds before asking for a new OTP.",
                new { retryAfterSeconds = saved.RetryAfterSeconds });

        string? devOtp = null;
        if (_smsSettings.Enabled)
        {
            if (string.IsNullOrWhiteSpace(_smsSettings.OtpMessageTemplate))
            {
                _logger.LogError("Sms:OtpMessageTemplate is empty; set it to the DLT-approved OTP template.");
                return LoginOutcome<SendLoginOtpResultDto>.Fail(LoginStatus.SmsFailed,
                    "The OTP could not be sent. Please try again.");
            }

            var message = _smsSettings.OtpMessageTemplate
                .Replace("{otp}", otp)
                .Replace("{minutes}", (_otpSettings.ExpiresInSeconds / 60).ToString());

            if (!await _sms.SendAsync(user.Contact, message))
                return LoginOutcome<SendLoginOtpResultDto>.Fail(LoginStatus.SmsFailed,
                    "The OTP could not be sent. Please try again.");
        }
        else if (_environment.IsDevelopment())
        {
            // SMS turned off while developing: log it and hand it back so the flow can be tested.
            _logger.LogWarning("SMS disabled: login OTP for user {UserId} is {Otp}", user.UserId, otp);
            devOtp = otp;
        }
        else
        {
            return LoginOutcome<SendLoginOtpResultDto>.Fail(LoginStatus.SmsFailed,
                "SMS sending is turned off on the server.");
        }

        return LoginOutcome<SendLoginOtpResultDto>.Ok(new SendLoginOtpResultDto
        {
            MaskedContact = MaskContact(user.Contact),
            ExpiresInSeconds = _otpSettings.ExpiresInSeconds,
            ResendAfterSeconds = _otpSettings.ResendAfterSeconds,
            Otp = devOtp
        }, $"OTP sent to {MaskContact(user.Contact)}.");
    }

    // ---------- step 3 ----------

    public async Task<LoginOutcome<LoginResultDto>> LoginAsync(LoginRequestDto request, string? ipAddress, string? userAgent)
    {
        var centerId = request.CenterId!.Value;
        var (user, failure) = await CheckUserAndBranchAsync(request, centerId);
        if (user is null) return LoginOutcome<LoginResultDto>.Fail(failure!.Value.Status, failure.Value.Message);

        var isMultiLogin = user.IsMultiLogin == 1;

        // Single-login user still logged in elsewhere: never log them out here; the user must
        // choose "Force logout" (POST forceLogout) first. Checked BEFORE the OTP so it is not
        // used up and the same OTP works after the force logout.
        if (!isMultiLogin)
        {
            var sessions = (await _repository.GetActiveLoginSessionsAsync(user.UserId)).ToList();
            if (sessions.Count > 0)
                return ActiveSessionConflict(sessions);
        }

        if (IsOtpUser(user))
        {
            if (string.IsNullOrEmpty(request.Otp))
                return LoginOutcome<LoginResultDto>.Fail(LoginStatus.OtpRequired,
                    "Enter the OTP sent to your registered mobile number.");

            var verified = await _repository.VerifyLoginOtpAsync(
                user.UserId, centerId, OtpHash(user.UserId, request.Otp), _otpSettings.MaxAttempts);

            switch (verified)
            {
                case OtpVerifyStatus.Valid:
                    user.IsContactVerified = 1; // the SP marked the number verified
                    break;
                case OtpVerifyStatus.Wrong:
                    return LoginOutcome<LoginResultDto>.Fail(LoginStatus.OtpInvalid, "The OTP is incorrect.");
                case OtpVerifyStatus.TooManyAttempts:
                    return LoginOutcome<LoginResultDto>.Fail(LoginStatus.OtpTooManyAttempts,
                        "Too many wrong OTPs. Request a new OTP.");
                default:
                    return LoginOutcome<LoginResultDto>.Fail(LoginStatus.OtpExpired,
                        "The OTP has expired. Request a new OTP.");
            }
        }

        // ForceLogout = false: for a single-login user the SP refuses (-1) if a session
        // appeared since the check above, instead of logging it out.
        var refreshToken = _tokens.CreateRefreshToken();
        var session = await _repository.CreateLoginSessionAsync(new CreateLoginSessionCommand
        {
            UserId = user.UserId,
            CenterId = centerId,
            IsMultiLogin = isMultiLogin,
            ForceLogout = false,
            RefreshTokenHash = _tokens.Hash(refreshToken),
            RefreshTokenDays = _tokens.RefreshTokenDays,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
            IpAddress = ipAddress,
            UserAgent = userAgent is { Length: > 500 } ? userAgent[..500] : userAgent
        });

        // another device logged in between the check above and now
        if (session.Result != 1 || session.SessionId is null)
            return ActiveSessionConflict((await _repository.GetActiveLoginSessionsAsync(user.UserId)).ToList());

        var result = BuildLoginResult(user.UserId, user.UserName!, centerId, session.SessionId.Value,
            refreshToken, session.RefreshTokenExpiresOn!.Value);
        result.Name = user.Name;
        result.Email = user.Email;
        result.Contact = user.Contact;
        result.IsContactVerified = user.IsContactVerified == 1;
        result.IsEmailVerified = user.IsEmailVerified == 1;
        result.ContactVerificationRequired = user.IsContactVerified != 1;
        result.ForcedLogoutCount = session.ForcedLogoutCount;

        var message = session.ForcedLogoutCount > 0
            ? $"Logged in. {session.ForcedLogoutCount} other session(s) were logged out."
            : "Logged in successfully.";
        return LoginOutcome<LoginResultDto>.Ok(result, message);
    }

    // ---------- session ----------

    public async Task<LoginOutcome<LoginResultDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        var newRefreshToken = _tokens.CreateRefreshToken();
        var refreshed = await _repository.RefreshLoginSessionAsync(
            request.SessionId!.Value, _tokens.Hash(request.RefreshToken!),
            _tokens.Hash(newRefreshToken), _tokens.RefreshTokenDays);

        return refreshed.Result switch
        {
            1 => LoginOutcome<LoginResultDto>.Ok(
                BuildLoginResult(refreshed.UserId, refreshed.UserName ?? "", refreshed.CenterId,
                    request.SessionId.Value, newRefreshToken, refreshed.RefreshTokenExpiresOn!.Value),
                "Token refreshed."),
            -1 => LoginOutcome<LoginResultDto>.Fail(LoginStatus.SessionEnded,
                "This session has been logged out. Please log in again."),
            _ => LoginOutcome<LoginResultDto>.Fail(LoginStatus.RefreshTokenInvalid,
                "The refresh token is invalid or has expired. Please log in again.")
        };
    }

    public async Task<LoginOutcome<object>> LogoutAsync(Guid sessionId, int userId) =>
        await _repository.LogoutLoginSessionAsync(sessionId, userId, "Manual")
            ? LoginOutcome<object>.Ok(new { sessionId, userId }, "Logged out successfully.")
            : LoginOutcome<object>.Fail(LoginStatus.SessionEnded, "This session is already logged out.");

    public Task<bool> IsSessionActiveAsync(Guid sessionId, int userId) =>
        _repository.IsLoginSessionActiveAsync(sessionId, userId);

    // ---------- helpers ----------

    private async Task<(LoginUserRecord? User, (LoginStatus Status, string Message)? Failure)> CheckCredentialsAsync(
        LoginCredentialsDto request)
    {
        var user = await _repository.GetUserForLoginAsync(request.UserName!.Trim());

        var hash = user?.PasswordHash ?? _dummyHash;
        var verified = _hasher.VerifyHashedPassword(_hashUser, hash, request.Password!);
        if (user is null || verified == PasswordVerificationResult.Failed)
            return (null, (LoginStatus.InvalidCredentials, "Invalid user name or password."));

        if (user.IsActive != 1)
            return (null, (LoginStatus.UserInactive, "Your account is inactive. Contact the administrator."));

        return (user, null);
    }

    private async Task<(LoginUserRecord? User, (LoginStatus Status, string Message)? Failure)> CheckUserAndBranchAsync(
        LoginCredentialsDto request, int centerId)
    {
        var (user, failure) = await CheckCredentialsAsync(request);
        if (user is null) return (null, failure);

        var branches = await _repository.GetUserLoginBranchesAsync(user.UserId);
        if (!branches.Any(b => b.CenterId == centerId))
            return (null, (LoginStatus.BranchNotAllowed, $"You are not active in branch {centerId}."));

        return (user, null);
    }

    private LoginResultDto BuildLoginResult(
        int userId, string userName, int centerId, Guid sessionId, string refreshToken, DateTime refreshExpiresOn)
    {
        var (accessToken, expiresOnUtc, expiresIn) = _tokens.CreateAccessToken(userId, userName, centerId, sessionId);
        return new LoginResultDto
        {
            UserId = userId,
            UserName = userName,
            CenterId = centerId,
            SessionId = sessionId,
            TokenType = "Bearer",
            AccessToken = accessToken,
            AccessTokenExpiresOn = expiresOnUtc,
            ExpiresIn = expiresIn,
            RefreshToken = refreshToken,
            RefreshTokenExpiresOn = refreshExpiresOn
        };
    }

    private static LoginOutcome<LoginResultDto> ActiveSessionConflict(List<ActiveLoginSessionDto> sessions) =>
        LoginOutcome<LoginResultDto>.Fail(LoginStatus.ActiveSessionExists,
            "You are already logged in on another device. Force logout that device to continue.",
            new { activeSessions = sessions });

    private static bool IsOtpUser(LoginUserRecord user) =>
        string.Equals(user.LoginTypeName, WithOtpLoginType, StringComparison.OrdinalIgnoreCase);

    private string OtpHash(int userId, string otp) => _tokens.Hash($"{userId}:{otp}");

    private static string? MaskContact(string? contact) =>
        string.IsNullOrWhiteSpace(contact) ? null
        : contact.Length <= 4 ? "****"
        : new string('*', contact.Length - 4) + contact[^4..];
}
