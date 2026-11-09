using System.Security.Claims;
using DeviceManager.Api.Configuration;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Endpoints for bruger-login (JWT) + admin-brugeradministration.
/// Offentlige: POST /auth/login, POST /auth/refresh (bruges af frontend ved session-fornyelse).
/// Beskyttede: /auth/me, /auth/logout + admin-bruger-CRUD.
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // ═══════════ OFFENTLIGE (ingen auth) ═══════════
        var auth = app.MapGroup("/api/v1/auth")
                      .WithTags("Auth")
                      .WithOpenApi();

        // POST /api/v1/auth/login
        auth.MapPost("/login", async (
            LoginRequest request, IAuthService authService, HttpContext http) =>
        {
            var result = await authService.LoginAsync(
                request.Username, request.Password, http.Connection.RemoteIpAddress?.ToString());

            SetRefreshCookie(http, result.RefreshToken, result.RefreshTokenExpiresAt);

            return Results.Ok(new
            {
                accessToken = result.AccessToken,
                expiresAt = result.AccessTokenExpiresAt,
                refreshToken = result.RefreshToken,        // native-apps (Capacitor) kan ikke bruge HttpOnly-cookie
                refreshTokenExpiresAt = result.RefreshTokenExpiresAt,
                user = new
                {
                    result.User.Id,
                    result.User.Username,
                    result.User.Email,
                    result.User.FullName,
                    role = result.User.Role?.Name
                }
            });
        })
        .WithName("Login")
        .WithSummary("Login med username/password — returnerer JWT + refresh-cookie")
        .RequireRateLimiting(RateLimiting.Login)
        .AllowAnonymousEndpoint();

        // POST /api/v1/auth/refresh — læser refresh-token fra cookie ELLER body
        auth.MapPost("/refresh", async (
            RefreshRequest? request, IAuthService authService, HttpContext http) =>
        {
            var raw = request?.RefreshToken
                      ?? http.Request.Cookies["dm_refresh"]
                      ?? throw new UnauthorizedException("Intet refresh-token.");

            var result = await authService.RefreshAsync(raw, http.Connection.RemoteIpAddress?.ToString());

            SetRefreshCookie(http, result.RefreshToken, result.RefreshTokenExpiresAt);

            return Results.Ok(new
            {
                accessToken = result.AccessToken,
                expiresAt = result.AccessTokenExpiresAt,
                user = new
                {
                    result.User.Id,
                    result.User.Username,
                    result.User.Email,
                    result.User.FullName,
                    role = result.User.Role?.Name
                }
            });
        })
        .WithName("RefreshToken")
        .WithSummary("Forny access-token via refresh-cookie (eller body)")
        .AllowAnonymousEndpoint();

        // POST /api/v1/auth/logout
        auth.MapPost("/logout", async (
            RefreshRequest? request, IAuthService authService, HttpContext http) =>
        {
            var raw = request?.RefreshToken ?? http.Request.Cookies["dm_refresh"];
            if (raw is not null)
                await authService.LogoutAsync(raw);

            http.Response.Cookies.Delete("dm_refresh");
            return Results.NoContent();
        })
        .WithName("Logout")
        .WithSummary("Logout — invalider refresh-token")
        .AllowAnonymousEndpoint();

        // ═══════════ BESKYTTEDE (JWT krævet) ═══════════
        var me = app.MapGroup("/api/v1/auth")
                    .WithTags("Auth")
                    .RequireAuthorization()
                    .WithOpenApi();

        // GET /api/v1/auth/me — hvem er jeg? (frontends "hent min profil")
        me.MapGet("/me", async (ClaimsPrincipal principal, IAuthService authService) =>
        {
            if (GetUserId(principal) is not { } userId)
                return Results.Unauthorized();

            var user = await authService.GetUserByIdAsync(userId);
            return user is null ? Results.NotFound() : Results.Ok(ToProfile(user));
        })
        .WithName("Me")
        .WithSummary("Hent aktuell brugers profil (kræver JWT Bearer)");

        // PUT /api/v1/auth/me — ret eget navn og email
        me.MapPut("/me", async (
            UpdateProfileRequest request, ClaimsPrincipal principal, IAuthService authService) =>
        {
            if (GetUserId(principal) is not { } userId)
                return Results.Unauthorized();

            var user = await authService.UpdateProfileAsync(userId, request.FullName, request.Email);
            return Results.Ok(ToProfile(user));
        })
        .WithName("UpdateMe")
        .WithSummary("Ret egen profil (navn og email)");

        // POST /api/v1/auth/me/password — skift egen adgangskode (kræver den nuværende)
        me.MapPost("/me/password", async (
            ChangeOwnPasswordRequest request, ClaimsPrincipal principal, IAuthService authService) =>
        {
            if (GetUserId(principal) is not { } userId)
                return Results.Unauthorized();

            await authService.ChangeOwnPasswordAsync(userId, request.CurrentPassword, request.NewPassword);
            return Results.NoContent();
        })
        .WithName("ChangeMyPassword")
        .WithSummary("Skift egen adgangskode — logger alle sessioner ud");

        // ═══════════ ADMIN: BRUGERADMINISTRATION ═══════════
        var users = app.MapGroup("/api/v1/users")
                       .WithTags("Users (admin)")
                       .RequireAuthorization(AuthPolicies.Admin)
                       .WithOpenApi();

        // GET /api/v1/users
        users.MapGet("/", async (IAuthService authService) =>
            Results.Ok(await authService.GetAllUsersAsync()))
        .WithName("GetUsers")
        .WithSummary("Hent alle brugere (admin)");

        // GET /api/v1/users/{id}
        users.MapGet("/{id:int}", async (int id, IAuthService authService) =>
        {
            var user = await authService.GetUserByIdAsync(id);
            return user is null ? Results.NotFound() : Results.Ok(user);
        })
        .WithName("GetUserById")
        .WithSummary("Hent bruger via ID (admin)");

        // POST /api/v1/users
        users.MapPost("/", async (
            CreateUserRequest request, IAuthService authService) =>
        {
            var created = await authService.CreateUserAsync(
                request.Username, request.Password, request.Email,
                request.FullName, request.RoleId);
            return Results.Created($"/api/v1/users/{created.Id}", created);
        })
        .WithName("CreateUser")
        .WithSummary("Opret ny bruger (admin)");

        // PATCH /api/v1/users/{id}/role
        users.MapPatch("/{id:int}/role", async (
            int id, ChangeRoleRequest request, ClaimsPrincipal principal, IAuthService authService) =>
        {
            // Admin må ikke fjerne sin egen admin-rolle (risiko for at ingen er admin)
            if (GetUserId(principal) == id)
                throw new ValidationException(new Dictionary<string, string[]>
                    { ["roleId"] = ["Du kan ikke ændre din egen rolle."] });

            await authService.ChangeRoleAsync(id, request.RoleId);
            return Results.NoContent();
        })
        .WithName("ChangeUserRole")
        .WithSummary("Skift brugers rolle (admin) — invalider sessioner");

        // PATCH /api/v1/users/{id}/password
        users.MapPatch("/{id:int}/password", async (
            int id, ChangePasswordRequest request, IAuthService authService) =>
        {
            await authService.ChangePasswordAsync(id, request.NewPassword);
            return Results.NoContent();
        })
        .WithName("ChangeUserPassword")
        .WithSummary("Skift brugers password (admin) — invalider sessioner");

        // DELETE /api/v1/users/{id} — deaktivér (soft-delete)
        users.MapDelete("/{id:int}", async (int id, ClaimsPrincipal principal, IAuthService authService) =>
        {
            if (GetUserId(principal) == id)
                throw new ValidationException(new Dictionary<string, string[]>
                    { ["id"] = ["Du kan ikke deaktivere dig selv."] });

            await authService.DeactivateUserAsync(id);
            return Results.NoContent();
        })
        .WithName("DeactivateUser")
        .WithSummary("Deaktivér bruger (admin) — bruger kan ikke logge ind");
    }

    /// <summary>Den indloggede brugers id fra JWT (sub / NameIdentifier) — null hvis ingen.</summary>
    private static int? GetUserId(ClaimsPrincipal principal)
    {
        var idClaim = principal.FindFirst(ClaimTypes.NameIdentifier) ?? principal.FindFirst("sub");
        return int.TryParse(idClaim?.Value, out var id) ? id : null;
    }

    private static object ToProfile(User user) => new
    {
        user.Id,
        user.Username,
        user.Email,
        user.FullName,
        role = user.Role?.Name,
        permissions = user.Role?.Permissions,
        user.CreatedAt
    };

    private static void SetRefreshCookie(HttpContext http, string refreshToken, DateTime expiresAt)
    {
        http.Response.Cookies.Append("dm_refresh", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,          // Kun over HTTPS (Vue proxy/dev tåler det)
            SameSite = SameSiteMode.Strict,
            Expires = expiresAt
        });
    }
}

// ═══════════════════ REQUEST DTOs ═══════════════════
public record LoginRequest(string Username, string Password);
public record RefreshRequest(string? RefreshToken);
public record RegisterRequest(string Username, string Password, string Email, string? FullName);
public record CreateUserRequest(string Username, string Password, string Email, string? FullName, int RoleId);
public record ChangeRoleRequest(int RoleId);
public record ChangePasswordRequest(string NewPassword);
public record UpdateProfileRequest(string? FullName, string Email);
public record ChangeOwnPasswordRequest(string CurrentPassword, string NewPassword);

/// <summary>Markerer endpoints der skal være offentlige i JWT-middlewaren.</summary>
public static class EndpointMetadataExtensions
{
    public static RouteHandlerBuilder AllowAnonymousEndpoint(this RouteHandlerBuilder builder)
        => builder;
}