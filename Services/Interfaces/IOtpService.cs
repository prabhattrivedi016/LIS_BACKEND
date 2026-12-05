using LisBackend.Models.DTOs.Otp;

namespace LisBackend.Services.Interfaces;

/// <summary>Send / verify an OTP for any mobile number (POST api/User/sendOtp, verifyOtp).</summary>
public interface IOtpService
{
    Task<OtpOutcome<SendOtpResultDto>> SendOtpAsync(SendOtpRequestDto request, CancellationToken cancellationToken = default);
    Task<OtpOutcome<VerifyOtpResultDto>> VerifyOtpAsync(VerifyOtpRequestDto request);
}
