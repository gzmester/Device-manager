using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Middleware;

/// <summary>
/// API-nøgle autentifikationsmiddleware.
/// Validerer API-nøgler via prefix (tbx_...) → SHA-256 hash lookup.
/// Demonstrerer Clean Architecture: middleware bruger IApiKeyService via interface.
/// </summary>
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string ApiKeyHeaderName = "X-API-Key";

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IApiKeyService apiKeyService)
    {
        // Spring over endpoints der ikke kræver auth (fx Swagger, health check)
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeader))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "API-nøgle mangler. Brug X-API-Key header." });
            return;
        }

        var apiKey = apiKeyHeader.ToString();
        var validatedKey = await apiKeyService.ValidateAsync(apiKey);

        if (validatedKey is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Ugyldig eller udløbet API-nøgle." });
            return;
        }

        // Gem API-nøgle info i HttpContext til senere brug (authorization, logging)
        context.Items["ApiKey"] = validatedKey;
        context.Items["RoleId"] = validatedKey.RoleId;

        await _next(context);
    }

    private static bool IsPublicEndpoint(PathString path)
    {
        return path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/openapi")
            || path.StartsWithSegments("/health");
    }
}