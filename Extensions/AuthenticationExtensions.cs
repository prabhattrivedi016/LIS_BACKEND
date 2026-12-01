using System.Text;
using LisBackend.Models.Common;
using LisBackend.Services;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace LisBackend.Extensions;

public static class AuthenticationExtensions
{
    /// <summary>
    /// JWT Bearer authentication for [Authorize] endpoints. Besides the signature and expiry,
    /// every token's session (sid claim) must still be live in LoginHistoryMaster, so a logged-out
    /// or force-logged-out session's access token stops working at once.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
        if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
            throw new InvalidOperationException(
                "Jwt:Key is missing or shorter than 32 bytes. Set it with: dotnet user-secrets set \"Jwt:Key\" \"<random>\"");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // keep "sub", "sid", "centerId" as they are
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "unique_name"
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        // the token's session (sid) must be live AND belong to the token's user (userId)
                        var sid = context.Principal?.FindFirst(TokenService.SessionIdClaim)?.Value;
                        var uid = context.Principal?.FindFirst(TokenService.UserIdClaim)?.Value;
                        var login = context.HttpContext.RequestServices.GetRequiredService<ILoginService>();
                        if (!Guid.TryParse(sid, out var sessionId) || !int.TryParse(uid, out var userId)
                            || !await login.IsSessionActiveAsync(sessionId, userId))
                            context.Fail("This session has been logged out.");
                    },
                    // 401 / 403 in the usual { success, message, data } envelope
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        var message = context.AuthenticateFailure?.Message == "This session has been logged out."
                            ? "This session has been logged out. Please log in again."
                            : "Please log in again.";
                        await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message));
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail("You are not allowed to do this."));
                    }
                };
            });

        services.AddAuthorization();
        return services;
    }
}
