using LisBackend.Extensions;
using LisBackend.Middleware;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Logging: console + one .txt file per day (settings in appsettings.json -> "Serilog")
builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

builder.Services.AddControllers();

// Swagger, including HTTP QUERY support (see Extensions/SwaggerExtensions.cs)
builder.Services.AddSwaggerDocumentation();

// Database, Redis cache, repositories and services
builder.Services.AddApplicationServices(builder.Configuration);

// JWT Bearer for [Authorize] endpoints; the token's session must still be live
// (Jwt:Key comes from user-secrets, see Extensions/AuthenticationExtensions.cs)
builder.Services.AddJwtAuthentication(builder.Configuration);

// Rate limiting (limits are in appsettings.json -> "RateLimiting")
builder.Services.AddApiRateLimiting(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Behind a reverse proxy (IIS / nginx), take the client IP from X-Forwarded-For. By default only
// proxies on this machine are trusted; add others to KnownProxies / KnownNetworks when deployed.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

var app = builder.Build();

// Before everything that reads the client IP (login history, rate limiting, logging).
app.UseForwardedHeaders();

// First, so every request/response is logged, including errors and 429s.
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}
else
{
    // Only force HTTPS outside Development. In Development, redirecting http://localhost:5280
    // to https://localhost:7074 makes the browser block PATCH/PUT/DELETE from Swagger
    // ("Failed to fetch"), because a redirect to another origin needs a CORS preflight.
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseCors();
// uploaded files (wwwroot), e.g. editor images at /uploads/editor/... (public, so printed reports show them)
app.UseStaticFiles();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
