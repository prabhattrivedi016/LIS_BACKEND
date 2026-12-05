using LisBackend.Models.Common;
using LisBackend.Models.DTOs.Login;
using LisBackend.Models.DTOs.Otp;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace LisBackend.Services;

/// <summary>
/// Mobile OTP: saves the OTP hash (dbo.usp_CreateMobileOtp), sends it through <see cref="IOtpSmsSender"/>
/// and checks it (dbo.usp_VerifyMobileOtp). Expiry, resend gap and max attempts = "LoginOtp" settings.
/// </summary>
public class OtpService : IOtpService
{
    private const string DefaultPurpose = "general";

    private readonly IOtpRepository _repository;
    private readonly IOtpSmsSender _otpSms;
    private readonly ITokenService _tokens;
    private readonly ICurrentUserService _currentUser;
    private readonly LoginOtpSettings _settings;

    public OtpService(IOtpRepository repository, IOtpSmsSender otpSms, ITokenService tokens,
        ICurrentUserService currentUser, IOptions<LoginOtpSettings> settings)
    {
        _repository = repository;
        _otpSms = otpSms;
        _tokens = tokens;
        _currentUser = currentUser;
        _settings = settings.Value;
    }

    public async Task<OtpOutcome<SendOtpResultDto>> SendOtpAsync(SendOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var mobile = request.Mobile!.Trim();
        var purpose = Purpose(request.Purpose);
        var otp = _otpSms.GenerateOtp();

        var saved = await _repository.CreateMobileOtpAsync(mobile, purpose, OtpHash(mobile, purpose, otp),
            _settings.ExpiresInSeconds, _settings.ResendAfterSeconds, _currentUser.UserName);

        if (saved.Result != 1)
            return OtpOutcome<SendOtpResultDto>.Fail(OtpStatus.OtpResendTooSoon,
                $"Please wait {saved.RetryAfterSeconds} seconds before asking for a new OTP.",
                new { retryAfterSeconds = saved.RetryAfterSeconds });

        var sent = await _otpSms.SendOtpAsync(mobile, otp, _settings.ExpiresInSeconds, cancellationToken);
        if (!sent.Sent)
            return OtpOutcome<SendOtpResultDto>.Fail(OtpStatus.SmsFailed, sent.Error ?? "The OTP could not be sent.");

        var masked = Mask(mobile);
        return OtpOutcome<SendOtpResultDto>.Ok(new SendOtpResultDto
        {
            MaskedMobile = masked,
            Purpose = purpose,
            ExpiresInSeconds = _settings.ExpiresInSeconds,
            ResendAfterSeconds = _settings.ResendAfterSeconds,
            Otp = sent.DevOtp
        }, $"OTP sent to {masked}.");
    }

    public async Task<OtpOutcome<VerifyOtpResultDto>> VerifyOtpAsync(VerifyOtpRequestDto request)
    {
        var mobile = request.Mobile!.Trim();
        var purpose = Purpose(request.Purpose);

        var status = await _repository.VerifyMobileOtpAsync(mobile, purpose,
            OtpHash(mobile, purpose, request.Otp!.Trim()), _settings.MaxAttempts, _currentUser.UserName);

        return status switch
        {
            OtpVerifyStatus.Valid => OtpOutcome<VerifyOtpResultDto>.Ok(
                new VerifyOtpResultDto { Mobile = mobile, Purpose = purpose, IsVerified = 1 },
                "Mobile number verified."),
            OtpVerifyStatus.Wrong => OtpOutcome<VerifyOtpResultDto>.Fail(OtpStatus.OtpInvalid, "The OTP is incorrect."),
            OtpVerifyStatus.TooManyAttempts => OtpOutcome<VerifyOtpResultDto>.Fail(OtpStatus.OtpTooManyAttempts,
                "Too many wrong OTPs. Request a new OTP."),
            _ => OtpOutcome<VerifyOtpResultDto>.Fail(OtpStatus.OtpExpired, "The OTP has expired. Request a new OTP.")
        };
    }

    private static string Purpose(string? purpose) =>
        string.IsNullOrWhiteSpace(purpose) ? DefaultPurpose : purpose.Trim().ToLowerInvariant();

    private string OtpHash(string mobile, string purpose, string otp) => _tokens.Hash($"mobile:{mobile}:{purpose}:{otp}");

    private static string Mask(string mobile) => new string('*', mobile.Length - 4) + mobile[^4..];
}
