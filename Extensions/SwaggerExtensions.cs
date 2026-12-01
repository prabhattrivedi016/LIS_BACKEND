using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace LisBackend.Extensions;

/// <summary>
/// Swagger setup, including support for the HTTP QUERY method.
///
/// OpenAPI 3.0 (and Swagger UI) has no QUERY verb, so:
///  1. QUERY actions are documented as POST (that gives Swagger UI a JSON body editor and "Try it out").
///  2. A Swagger UI request interceptor turns those POST calls back into real QUERY requests
///     before they are sent, so the server only ever receives QUERY.
/// </summary>
public static class SwaggerExtensions
{
    private const string QueryMethod = "QUERY";

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddTransient<IApiDescriptionProvider, QueryMethodApiDescriptionProvider>();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "LIS Backend API", Version = "v1" });
            c.OperationFilter<QueryMethodOperationFilter>();

            // "Authorize" button: paste the accessToken from api/User/userLogin for [Authorize] endpoints
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "accessToken from POST /api/User/userLogin"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            });
        });

        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        // Routes of every QUERY action, e.g. "/api/admin/searchcentermaster" (lower-case).
        var queryRoutes = app.Services.GetRequiredService<IActionDescriptorCollectionProvider>()
            .ActionDescriptors.Items
            .Where(IsQueryAction)
            .Select(a => "/" + a.AttributeRouteInfo!.Template!.Trim('/').ToLowerInvariant())
            .Distinct()
            .ToArray();

        // Swashbuckle embeds this function inside JSON.parse('...') in index.html, so it must be
        // ONE line with NO double quotes or backslashes, or the whole Swagger UI fails to load.
        var routeList = string.Join(",", queryRoutes.Select(r => $"'{r}'"));
        var interceptor =
            "(req) => { " +
            $"const queryRoutes = [{routeList}]; " +
            "if (req.method === 'POST' && queryRoutes.includes(new URL(req.url, window.location.origin).pathname.toLowerCase())) { req.method = 'QUERY'; } " +
            "return req; }";

        app.UseSwagger();
        app.UseSwaggerUI(c => c.UseRequestInterceptor(interceptor));

        return app;
    }

    internal static bool IsQueryAction(ActionDescriptor action) =>
        action.AttributeRouteInfo?.Template is not null &&
        action.ActionConstraints?.OfType<HttpMethodActionConstraint>()
            .Any(c => c.HttpMethods.Contains(QueryMethod, StringComparer.OrdinalIgnoreCase)) == true;

    /// <summary>Shows QUERY actions to Swagger as POST (Swashbuckle throws on unknown verbs).</summary>
    private sealed class QueryMethodApiDescriptionProvider : IApiDescriptionProvider
    {
        public int Order => 0; // after the default MVC provider (-1000)

        public void OnProvidersExecuting(ApiDescriptionProviderContext context) { }

        public void OnProvidersExecuted(ApiDescriptionProviderContext context)
        {
            foreach (var description in context.Results)
            {
                if (string.Equals(description.HttpMethod, QueryMethod, StringComparison.OrdinalIgnoreCase))
                    description.HttpMethod = "POST";
            }
        }
    }

    /// <summary>Labels QUERY operations so readers know the real HTTP method.</summary>
    private sealed class QueryMethodOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (!IsQueryAction(context.ApiDescription.ActionDescriptor))
                return;

            var name = string.IsNullOrWhiteSpace(operation.Summary)
                ? context.MethodInfo.Name
                : operation.Summary;
            operation.Summary = "[QUERY] " + name;
            operation.Extensions["x-http-method"] = new OpenApiString(QueryMethod);
        }
    }
}
