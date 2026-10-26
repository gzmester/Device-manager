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
        // Spring over CORS-preflight (OPTIONS) — UseCors håndterer dem,
        // og ellers ville denne middleware returnere 401 før CORS-headers sættes.
        if (string.Equals(context.Request.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Spring over endpoints der ikke kræver auth (fx Swagger, health check, login/refresh)
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Hvis JWT allerede har autentificeret brugeren (ClaimsPrincipal sat) → OK!
        if (context.User.Identity?.IsAuthenticated == true)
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

        // Byg ClaimsPrincipal — krævet for at RequireAuthorization-endpoints accepterer ApiKey-kald
        var roleName = validatedKey.Role?.Name ?? "viewer";
        var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.NameIdentifier, validatedKey.Id.ToString()),
            new(System.Security.Claims.ClaimTypes.Role, roleName),
            new("auth_type", "api_key"),
            new("key_prefix", validatedKey.KeyPrefix)
        };
        var identity = new System.Security.Claims.ClaimsIdentity(claims, "ApiKey");
        context.User = new System.Security.Claims.ClaimsPrincipal(identity);

        context.Items["ApiKey"] = validatedKey;
        context.Items["RoleId"] = validatedKey.RoleId;

        await _next(context);
    }

    private static bool IsPublicEndpoint(PathString path)
    {
        return path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/scalar")
            || path.StartsWithSegments("/openapi")
            || path.StartsWithSegments("/health")
            || path.StartsWithSegments("/api/v1/auth/login")
            || path.StartsWithSegments("/api/v1/auth/refresh")
            || path.StartsWithSegments("/api/v1/auth/logout");
    }
}