using System.Security.Cryptography;
using LisBackend.Models.Common;
using LisBackend.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace LisBackend.Services;

/// <summary>
/// OTP over SMS: builds the message from Sms:OtpMessageTemplate ({otp}, {minutes}) and sends it through
/// the SMS Guru gateway (<see cref="SmsGuruSmsSender"/>). Sms:Enabled = false: Development logs and
/// returns the OTP; any other environment refuses.
/// </summary>
public class OtpSmsSender : IOtpSmsSender
{
    private readonly ISmsSender _sms;
    private readonly SmsSettings _settings;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<OtpSmsSender> _logger;

    public OtpSmsSender(ISmsSender sms, IOptions<SmsSettings> settings, IHostEnvironment environment,
        ILogger<OtpSmsSender> logger)
    {
        _sms = sms;
        _settings = settings.Value;
        _environment = environment;
        _logger = logger;
    }

    public string GenerateOtp() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    public async Task<OtpSmsResult> SendOtpAsync(string mobile, string otp, int expiresInSeconds,
        CancellationToken cancellationToken = default)
    {
        if (!_settings.Enabled)
        {
            if (!_environment.IsDevelopment())
                return new OtpSmsResult(false, null, "SMS sending is turned off on the server.");

            // SMS turned off while developing: log it and hand it back so the flow can be tested.
            _logger.LogWarning("SMS disabled: OTP for {Mobile} is {Otp}", Mask(mobile), otp);
            return new OtpSmsResult(true, otp);
        }

        if (string.IsNullOrWhiteSpace(_settings.OtpMessageTemplate))
        {
            _logger.LogError("Sms:OtpMessageTemplate is empty; set it to the DLT-approved OTP template.");
            return new OtpSmsResult(false, null, "The OTP could not be sent. Please try again.");
        }

        var minutes = Math.Max(1, expiresInSeconds / 60);
        var message = _settings.OtpMessageTemplate
            .Replace("{otp}", otp)
            .Replace("{minutes}", minutes.ToString());

        return await _sms.SendAsync(mobile, message, cancellationToken)
            ? new OtpSmsResult(true, null)
            : new OtpSmsResult(false, null, "The OTP could not be sent. Please try again.");
    }

    private static string Mask(string mobile) =>
        mobile.Length <= 4 ? "****" : new string('*', mobile.Length - 4) + mobile[^4..];
}
