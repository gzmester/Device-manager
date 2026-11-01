using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace DeviceManager.Api.Configuration;

/// <summary>
/// Navngivne autorisations-politikker. Brug fx .RequireAuthorization(AuthPolicies.Admin).
/// </summary>
public static class AuthPolicies
{
    public const string Admin = "Admin";

    public static void AddAuthPolicies(this AuthorizationOptions options)
    {
        // JWT'en har claim "role" (kan blive mappet til ClaimTypes.Role) — accepter begge
        options.AddPolicy(Admin, policy => policy
            .RequireAuthenticatedUser()
            .RequireAssertion(ctx => ctx.User.Claims.Any(c =>
                (c.Type == "role" || c.Type == ClaimTypes.Role) && c.Value == "admin")));
    }
}
