using System.Globalization;
using System.Threading.RateLimiting;
using LisBackend.Models.Common;
using Microsoft.AspNetCore.RateLimiting;

namespace LisBackend.Extensions;

public static class RateLimitingExtensions
{
    /// <summary>Name of the stricter policy, e.g. [EnableRateLimiting(RateLimitingExtensions.StrictPolicy)].</summary>
    public const string StrictPolicy = "strict";

    /// <summary>
    /// Global limit per client IP for every endpoint, plus a stricter named policy
    /// for sensitive endpoints. Limits come from the "RateLimiting" section of appsettings.json.
    /// </summary>
    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection("RateLimiting");
        var global = section.GetSection("Global").Get<LimitSettings>() ?? new LimitSettings(100, 60);
        var strict = section.GetSection("Strict").Get<LimitSettings>() ?? new LimitSettings(10, 60);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Applies to every request, counted separately for each client IP.
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(GetClientIp(context), _ => ToOptions(global)));

            // Opt-in stricter policy, also per client IP.
            options.AddPolicy(StrictPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(GetClientIp(context), _ => ToOptions(strict)));

            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("Too many requests. Please try again later."),
                    cancellationToken);
            };
        });

        return services;
    }

    private static string GetClientIp(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static FixedWindowRateLimiterOptions ToOptions(LimitSettings s) => new()
    {
        PermitLimit = s.PermitLimit,
        Window = TimeSpan.FromSeconds(s.WindowSeconds),
        QueueLimit = 0,
        AutoReplenishment = true
    };

    private record LimitSettings(int PermitLimit, int WindowSeconds);
}
