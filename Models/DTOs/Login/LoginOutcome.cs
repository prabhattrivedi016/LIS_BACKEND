namespace LisBackend.Models.DTOs.Login;

/// <summary>Why a login step stopped; the controller turns it into the HTTP status.</summary>
public enum LoginStatus
{
    Success,
    InvalidCredentials,        // 401 unknown user name or wrong password (same message for both)
    UserInactive,              // 403
    NoBranches,                // 403 the user is not active in any active branch
    BranchNotAllowed,          // 403 centerId is not one of the user's branches
    OtpNotRequired,            // 400 sendLoginOtp for a withoutOTP user
    NoContact,                 // 400 withOTP user without a registered mobile number
    OtpRequired,               // 400 login without otp for a withOTP user
    OtpInvalid,                // 401 wrong otp (attempts left)
    OtpExpired,                // 401 no / expired / closed otp: send a new one
    OtpTooManyAttempts,        // 401 otp closed after too many wrong tries
    OtpResendTooSoon,          // 429
    SmsFailed,                 // 502 gateway refused / unreachable
    ActiveSessionExists,       // 409 isMultiLogin = 0 and still logged in elsewhere: force logout first
    SessionEnded,              // 401 refresh / logout: session logged out or unknown
    RefreshTokenInvalid        // 401
}

/// <summary>Result of a login step: Status + message, and Data on success (or extra data on some failures).</summary>
public class LoginOutcome<T>
{
    public LoginStatus Status { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    /// <summary>Extra data for a failure: live sessions (409) or { retryAfterSeconds } (429).</summary>
    public object? FailureData { get; init; }

    public bool IsSuccess => Status == LoginStatus.Success;

    public static LoginOutcome<T> Ok(T data, string message) =>
        new() { Status = LoginStatus.Success, Data = data, Message = message };

    public static LoginOutcome<T> Fail(LoginStatus status, string message, object? failureData = null) =>
        new() { Status = status, Message = message, FailureData = failureData };
}
