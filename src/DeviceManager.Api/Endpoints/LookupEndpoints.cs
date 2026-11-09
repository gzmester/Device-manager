using DeviceManager.Api.Configuration;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for roller (admin/manager/viewer).
/// </summary>
public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/roles")
                       .WithTags("Roles")
                       .WithOpenApi();

        // GET /api/v1/roles
        group.MapGet("/", async (IRoleRepository roleRepository) =>
        {
            var roles = await roleRepository.GetAllAsync();
            return Results.Ok(roles);
        })
        .WithName("GetRoles")
        .WithSummary("Hent alle roller");

        // GET /api/v1/roles/{id}
        group.MapGet("/{id:int}", async (int id, IRoleRepository roleRepository) =>
        {
            var role = await roleRepository.GetByIdAsync(id);
            return role is null ? Results.NotFound() : Results.Ok(role);
        })
        .WithName("GetRoleById")
        .WithSummary("Hent rolle via ID");

        // GET /api/v1/roles/name/{name}
        group.MapGet("/name/{name}", async (string name, IRoleRepository roleRepository) =>
        {
            var role = await roleRepository.GetByNameAsync(name);
            return role is null ? Results.NotFound() : Results.Ok(role);
        })
        .WithName("GetRoleByName")
        .WithSummary("Hent rolle via navn (admin, manager, viewer)");
    }
}

/// <summary>
/// Minimal API endpoints for lookup-tabeller (categories, OS, departments, it_departments, statuses).
/// Understøtter CRUD — nyttigt til admin-dashboard og dropdowns.
/// </summary>
public static class LookupEndpoints
{
    /// <summary>
    /// Generisk registrering af CRUD-endpoints for en lookup-entitet.
    /// </summary>
    public static void MapLookupEndpoints<T>(this WebApplication app, string route, string tag)
        where T : class, ILookupEntity, new()
    {
        var group = app.MapGroup($"/api/v1/{route}")
                       .WithTags(tag)
                       .WithOpenApi();

        // GET /api/v1/{route}
        group.MapGet("/", async (ILookupRepository<T> repo) => Results.Ok(await repo.GetAllAsync()))
             .WithName($"Get{tag}")
             .WithSummary($"Hent alle {tag.ToLower()}");

        // GET /api/v1/{route}/{id}
        group.MapGet("/{id:int}", async (int id, ILookupRepository<T> repo) =>
        {
            var item = await repo.GetByIdAsync(id);
            return item is null ? Results.NotFound() : Results.Ok(item);
        })
        .WithName($"Get{tag}ById")
        .WithSummary($"Hent {tag.ToLower()} via ID");

        // POST /api/v1/{route}
        group.MapPost("/", async (CreateLookupRequest request, ILookupRepository<T> repo) =>
        {
            var created = await repo.AddAsync(new T { Name = request.Name });
            return Results.Created($"/api/v1/{route}/{created.Id}", created);
        })
        .WithName($"Create{tag}")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary($"Opret ny {tag.ToLower()}");

        // PUT /api/v1/{route}/{id}
        group.MapPut("/{id:int}", async (int id, UpdateLookupRequest request, ILookupRepository<T> repo) =>
        {
            var item = await repo.GetByIdAsync(id);
            if (item is null) return Results.NotFound();
            item.Name = request.Name;
            await repo.UpdateAsync(item);
            return Results.NoContent();
        })
        .WithName($"Update{tag}")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary($"Opdatér {tag.ToLower()}");

        // DELETE /api/v1/{route}/{id}
        group.MapDelete("/{id:int}", async (int id, ILookupRepository<T> repo) =>
        {
            await repo.DeleteAsync(id);
            return Results.NoContent();
        })
        .WithName($"Delete{tag}")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary($"Slet {tag.ToLower()}");
    }

    public static void MapAllLookupEndpoints(this WebApplication app)
    {
        app.MapLookupEndpoints<Category>("categories", "Categories");
        app.MapLookupEndpoints<DeviceOs>("operatingsystems", "Operating Systems");
        app.MapLookupEndpoints<Department>("departments", "Departments");
        app.MapLookupEndpoints<ItDepartment>("itdepartments", "IT Departments");
        app.MapLookupEndpoints<Status>("statuses", "Statuses");
    }
}

/// <summary>
/// Request DTO til oprettelse af lookup-entitet.
/// </summary>
public record CreateLookupRequest(string Name);

/// <summary>
/// Request DTO til opdatering af lookup-entitet.
/// </summary>
public record UpdateLookupRequest(string Name);