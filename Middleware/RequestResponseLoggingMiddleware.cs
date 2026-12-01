using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace LisBackend.Middleware;

/// <summary>
/// Logs every API call (endpoint, client IP, status, duration, request body, response body)
/// to the daily log file configured in appsettings.json -> "Serilog".
/// </summary>
public partial class RequestResponseLoggingMiddleware
{
    private const int MaxBodyLength = 4096;

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Don't log Swagger UI traffic.
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();
        var requestBody = await ReadRequestBodyAsync(context.Request);

        var originalBody = context.Response.Body;
        await using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            buffer.Position = 0;
            var responseBody = await new StreamReader(buffer, Encoding.UTF8).ReadToEndAsync();
            buffer.Position = 0;
            await buffer.CopyToAsync(originalBody);
            context.Response.Body = originalBody;

            _logger.LogInformation(
                "HTTP {Method} {Endpoint} | Client: {ClientIp} | Status: {StatusCode} | {ElapsedMs} ms{NewLine}" +
                "  Request : {RequestBody}{NewLine}" +
                "  Response: {ResponseBody}",
                context.Request.Method,
                context.Request.Path + context.Request.QueryString,
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                Environment.NewLine,
                Prepare(requestBody),
                Environment.NewLine,
                Prepare(responseBody));
        }
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        if (request.ContentLength is null or 0 && !request.Headers.ContainsKey("Transfer-Encoding"))
            return string.Empty;

        request.EnableBuffering();
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }

    /// <summary>Masks secrets and truncates long bodies so log files stay safe and small.</summary>
    private static string Prepare(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            return "(empty)";

        body = SensitiveFieldRegex().Replace(body, "$1\"***\"");

        return body.Length > MaxBodyLength
            ? body[..MaxBodyLength] + $"... (truncated, {body.Length} chars)"
            : body;
    }

    // Matches "password": "...", "token": "...", etc. in JSON bodies.
    [GeneratedRegex("(\"(?:password|newPassword|oldPassword|confirmPassword|profilePassword|token|accessToken|refreshToken|secret|otp)\"\\s*:\\s*)\"(?:[^\"\\\\]|\\\\.)*\"",
        RegexOptions.IgnoreCase)]
    private static partial Regex SensitiveFieldRegex();
}
