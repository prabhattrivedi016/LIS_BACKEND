using System.Net;
using LisBackend.Exceptions;
using LisBackend.Models.Common;

namespace LisBackend.Middleware;

/// <summary>Turns unhandled exceptions into a consistent ApiResponse JSON body.</summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ConflictException ex)
        {
            await WriteAsync(context, HttpStatusCode.Conflict, ex.Message);
        }        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            var message = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.";
            await WriteAsync(context, HttpStatusCode.InternalServerError, message);
        }
    }

    private static Task WriteAsync(HttpContext context, HttpStatusCode status, string message)
    {
        context.Response.StatusCode = (int)status;
        return context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message));
    }
}
