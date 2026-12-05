using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.Otp;

/// <summary>Body of POST api/User/sendOtp.</summary>
public class SendOtpRequestDto
{
    /// <summary>10-digit Indian mobile number (starts 6-9) to send the OTP to.</summary>
    [Required(ErrorMessage = "mobile is required.")]
    [RegularExpression("^[6-9][0-9]{9}$", ErrorMessage = "mobile must be a 10 digit number starting with 6-9.")]
    public string? Mobile { get; set; }

    /// <summary>
    /// The form / flow asking for it, e.g. salesMaster, fieldBoy (letters, digits, _; max 30).
    /// Empty = general. verifyOtp must send the same value.
    /// </summary>
    [RegularExpression("^[A-Za-z0-9_]{1,30}$", ErrorMessage = "purpose may only have letters, digits and _ (max 30).")]
    public string? Purpose { get; set; }
}

/// <summary>Body of POST api/User/verifyOtp.</summary>
public class VerifyOtpRequestDto : SendOtpRequestDto
{
    [Required(ErrorMessage = "otp is required.")]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "otp must be 6 digits.")]
    public string? Otp { get; set; }
}

/// <summary>data of sendOtp.</summary>
public class SendOtpResultDto
{
    public string? MaskedMobile { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public int ExpiresInSeconds { get; set; }
    public int ResendAfterSeconds { get; set; }
    /// <summary>Only in Development with Sms:Enabled = false (nothing was sent).</summary>
    public string? Otp { get; set; }
}

/// <summary>data of verifyOtp.</summary>
public class VerifyOtpResultDto
{
    public string Mobile { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    /// <summary>1 = the number is verified.</summary>
    public int IsVerified { get; set; }
}

/// <summary>Row of dbo.usp_CreateMobileOtp.</summary>
public class CreateMobileOtpResult
{
    /// <summary>1 = saved, -1 = asked again too soon.</summary>
    public int Result { get; set; }
    public int RetryAfterSeconds { get; set; }
}

/// <summary>Why sendOtp / verifyOtp stopped; the controller turns it into the HTTP status.</summary>
public enum OtpStatus
{
    Success,
    OtpInvalid,          // 400 wrong otp (attempts left)
    OtpExpired,          // 400 no / expired / closed otp: send a new one
    OtpTooManyAttempts,  // 400 closed after too many wrong tries
    OtpResendTooSoon,    // 429 { retryAfterSeconds }
    SmsFailed            // 502 gateway refused / unreachable / SMS off
}

/// <summary>Result of sendOtp / verifyOtp.</summary>
public class OtpOutcome<T>
{
    public OtpStatus Status { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public object? FailureData { get; init; }
    public bool IsSuccess => Status == OtpStatus.Success;

    public static OtpOutcome<T> Ok(T data, string message) =>
        new() { Status = OtpStatus.Success, Data = data, Message = message };

    public static OtpOutcome<T> Fail(OtpStatus status, string message, object? failureData = null) =>
        new() { Status = status, Message = message, FailureData = failureData };
}
