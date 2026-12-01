namespace LisBackend.Models.DTOs.Login;

// Rows returned by the login stored procedures. Internal: never sent to the client as-is.

/// <summary>Row of dbo.usp_GetUserForLogin (includes PasswordHash: keep inside the service).</summary>
public class LoginUserRecord
{
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? Name { get; set; }
    public string? PasswordHash { get; set; }
    public int IsActive { get; set; }
    public int IsMultiLogin { get; set; }
    public int LoginType { get; set; }
    public string? LoginTypeName { get; set; }
    public string? Contact { get; set; }
    public string? Email { get; set; }
    public int IsContactVerified { get; set; }
    public int IsEmailVerified { get; set; }
    public string? ActiveInCenters { get; set; }
}

/// <summary>Row of dbo.usp_CreateLoginOtp.</summary>
public class CreateLoginOtpResult
{
    /// <summary>1 = saved, -1 = too soon after the previous OTP.</summary>
    public int Result { get; set; }
    public int RetryAfterSeconds { get; set; }
}

/// <summary>Result codes of dbo.usp_VerifyLoginOtp.</summary>
public enum OtpVerifyStatus
{
    Valid = 1,
    NotFoundOrExpired = -1,
    Wrong = -2,
    TooManyAttempts = -3
}

/// <summary>Row of dbo.usp_CreateLoginSession.</summary>
public class CreateLoginSessionResult
{
    /// <summary>1 = created (-1 only if ForceLogout = 0 found a live session; the service always forces it for single-login users).</summary>
    public int Result { get; set; }
    public Guid? SessionId { get; set; }
    public int LoginHistoryId { get; set; }
    public int ForcedLogoutCount { get; set; }
    public DateTime? RefreshTokenExpiresOn { get; set; }
}

/// <summary>Row of dbo.usp_RefreshLoginSession.</summary>
public class RefreshLoginSessionResult
{
    /// <summary>1 = rotated, -1 = session ended / unknown, -2 = refresh token wrong or expired.</summary>
    public int Result { get; set; }
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public int CenterId { get; set; }
    public DateTime? RefreshTokenExpiresOn { get; set; }
}

/// <summary>Values the login service passes to dbo.usp_CreateLoginSession.</summary>
public class CreateLoginSessionCommand
{
    public int UserId { get; set; }
    public int CenterId { get; set; }
    public bool IsMultiLogin { get; set; }
    public bool ForceLogout { get; set; }
    public string RefreshTokenHash { get; set; } = string.Empty;
    public int RefreshTokenDays { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Location { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
