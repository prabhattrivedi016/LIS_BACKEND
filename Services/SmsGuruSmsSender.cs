using LisBackend.Models.Common;
using LisBackend.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace LisBackend.Services;

/// <summary>
/// SMS Guru gateway (GET https://msg.smsguruonline.com/fe/api/v1/send?...), DLT route.
/// The message must match the DLT template registered under DltContentId.
/// </summary>
public class SmsGuruSmsSender : ISmsSender
{
    private readonly HttpClient _http;
    private readonly SmsSettings _settings;
    private readonly ILogger<SmsGuruSmsSender> _logger;

    public SmsGuruSmsSender(HttpClient http, IOptions<SmsSettings> settings, ILogger<SmsGuruSmsSender> logger)
    {
        _http = http;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string contactNumber, string message, CancellationToken cancellationToken = default)
    {
        var url = _settings.BaseUrl +
                  "?username=" + Uri.EscapeDataString(_settings.Username) +
                  "&password=" + Uri.EscapeDataString(_settings.Password) +
                  "&unicode=false" +
                  "&from=" + Uri.EscapeDataString(_settings.From) +
                  "&to=" + Uri.EscapeDataString(contactNumber) +
                  "&dltPrincipalEntityId=" + Uri.EscapeDataString(_settings.DltPrincipalEntityId) +
                  "&dltContentId=" + Uri.EscapeDataString(_settings.DltContentId) +
                  "&text=" + Uri.EscapeDataString(message);

        try
        {
            using var response = await _http.GetAsync(url, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            // never log the URL: it carries the gateway password
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("SMS gateway returned {Status} for {Mobile}: {Body}",
                    (int)response.StatusCode, Mask(contactNumber), Truncate(body));
                return false;
            }

            _logger.LogInformation("SMS sent to {Mobile}: {Body}", Mask(contactNumber), Truncate(body));
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "SMS gateway could not be reached for {Mobile}", Mask(contactNumber));
            return false;
        }
    }

    private static string Mask(string mobile) =>
        mobile.Length <= 4 ? "****" : new string('*', mobile.Length - 4) + mobile[^4..];

    private static string Truncate(string text) => text.Length <= 500 ? text : text[..500] + "...";
}
