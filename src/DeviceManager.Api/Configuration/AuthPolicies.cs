using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace DeviceManager.Api.Configuration;

/// <summary>
/// Navngivne autorisations-politikker. Brug fx .RequireAuthorization(AuthPolicies.Admin).
///
/// Rettigheder:
///   viewer  — må kun læse (GET)
///   manager — må også oprette/rette enheder og skifte status
///   admin   — alt, inkl. slet enheder, lookup-data, sync, API-nøgler, brugere og indstillinger
/// </summary>
public static class AuthPolicies
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";

    public static void AddAuthPolicies(this AuthorizationOptions options)
    {
        options.AddPolicy(Admin, policy => policy
            .RequireAuthenticatedUser()
            .RequireAssertion(ctx => HasRole(ctx.User, "admin")));

        options.AddPolicy(Manager, policy => policy
            .RequireAuthenticatedUser()
            .RequireAssertion(ctx => HasRole(ctx.User, "admin", "manager")));
    }

    // JWT'en har claim "role" (kan blive mappet til ClaimTypes.Role), API-nøgler
    // sætter ClaimTypes.Role i ApiKeyMiddleware — accepter begge
    private static bool HasRole(ClaimsPrincipal user, params string[] roles)
        => user.Claims.Any(c =>
            (c.Type == "role" || c.Type == ClaimTypes.Role) && roles.Contains(c.Value));
}
