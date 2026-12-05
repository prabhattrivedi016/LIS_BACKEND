using LisBackend.Models.DTOs.Login;
using LisBackend.Models.DTOs.Otp;

namespace LisBackend.Repositories.Interfaces;

/// <summary>Mobile number OTPs (dbo.MobileOtpMaster).</summary>
public interface IOtpRepository
{
    /// <summary>Runs dbo.usp_CreateMobileOtp.</summary>
    Task<CreateMobileOtpResult> CreateMobileOtpAsync(string mobile, string purpose, string otpHash,
        int expiresInSeconds, int resendAfterSeconds, string? modifiedBy);

    /// <summary>Runs dbo.usp_VerifyMobileOtp.</summary>
    Task<OtpVerifyStatus> VerifyMobileOtpAsync(string mobile, string purpose, string otpHash,
        int maxAttempts, string? modifiedBy);
}
