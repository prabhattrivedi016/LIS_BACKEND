namespace LisBackend.Models.Common;

/// <summary>"Jwt" section. Key comes from user-secrets / environment, never appsettings.json.</summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "LisBackend";
    public string Audience { get; set; } = "LisFrontend";
    /// <summary>HMAC-SHA256 signing key (at least 32 bytes). Also keys the OTP / refresh-token hashes.</summary>
    public string Key { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}

/// <summary>"LoginOtp" section.</summary>
public class LoginOtpSettings
{
    public const string SectionName = "LoginOtp";

    public int ExpiresInSeconds { get; set; } = 300;
    public int ResendAfterSeconds { get; set; } = 30;
    public int MaxAttempts { get; set; } = 5;
}

/// <summary>
/// "Sms" section (SMS Guru gateway). Username / Password come from user-secrets.
/// OtpMessageTemplate must match the DLT-approved template of DltContentId word for word;
/// {otp} and {minutes} are replaced.
/// </summary>
public class SmsSettings
{
    public const string SectionName = "Sms";

    /// <summary>false = don't call the gateway: the OTP is only logged (and returned in Development).</summary>
    public bool Enabled { get; set; }
    public string BaseUrl { get; set; } = "https://msg.smsguruonline.com/fe/api/v1/send";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string DltPrincipalEntityId { get; set; } = string.Empty;
    public string DltContentId { get; set; } = string.Empty;
    public string OtpMessageTemplate { get; set; } = string.Empty;
}
