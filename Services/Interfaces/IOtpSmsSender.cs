namespace LisBackend.Services.Interfaces;

/// <summary>
/// Generates OTPs and sends them by SMS through the real gateway (<see cref="ISmsSender"/>, SMS Guru)
/// using the DLT-approved template Sms:OtpMessageTemplate. Used by the login OTP and the mobile OTP APIs.
/// </summary>
public interface IOtpSmsSender
{
    /// <summary>Random 6-digit OTP (cryptographic RNG).</summary>
    string GenerateOtp();

    /// <summary>
    /// Sends <paramref name="otp"/> to <paramref name="mobile"/>. With Sms:Enabled = false in Development
    /// nothing is sent: the OTP is logged and returned in <see cref="OtpSmsResult.DevOtp"/>.
    /// </summary>
    Task<OtpSmsResult> SendOtpAsync(string mobile, string otp, int expiresInSeconds,
        CancellationToken cancellationToken = default);
}

/// <summary>Sent = the gateway accepted it (or Development fallback); DevOtp = the OTP, only when SMS is off in Development.</summary>
public record OtpSmsResult(bool Sent, string? DevOtp, string? Error = null);
