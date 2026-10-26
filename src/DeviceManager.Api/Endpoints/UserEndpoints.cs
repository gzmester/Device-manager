using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for brugeroversigten.
/// Brugere udledes af itreg grupperet på AUID (der findes ingen bruger-tabel).
/// </summary>
public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/users")
                       .WithTags("Users")
                       .WithOpenApi();

        // GET /api/v1/users?search=&department=&active=&page=1&pageSize=25
        group.MapGet("/", async (
            IUserService userService,
            string? search, string? department, bool? active,
            int page = 1, int pageSize = 25) =>
        {
            var result = await userService.GetUsersAsync(search, department, active, page, pageSize);
            return Results.Ok(result);
        })
        .WithName("GetUsers")
        .WithSummary("Søg i brugere");

        // GET /api/v1/users/stats
        group.MapGet("/stats", async (IUserService userService) =>
        {
            var stats = await userService.GetStatsAsync();
            return Results.Ok(stats);
        })
        .WithName("GetUserStats")
        .WithSummary("Nøgletal og afdelinger til brugersiden");

        // GET /api/v1/users/{auid}
        group.MapGet("/{auid}", async (string auid, IUserService userService) =>
        {
            var user = await userService.GetByAuidAsync(auid);
            return user is null ? Results.NotFound() : Results.Ok(user);
        })
        .WithName("GetUserByAuid")
        .WithSummary("Hent bruger og brugerens enheder via AUID");
    }
}
