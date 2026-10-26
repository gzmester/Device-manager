using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for medarbejderoversigten (Users-siden i frontend).
/// Medarbejdere udledes af device_users grupperet på AUID.
/// /api/v1/users er login-konti (AuthEndpoints) — derfor /employees her.
/// </summary>
public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/employees")
                       .WithTags("Employees")
                       .WithOpenApi();

        // GET /api/v1/employees?search=&department=&active=&page=1&pageSize=25
        group.MapGet("/", async (
            IEmployeeService employeeService,
            string? search, string? department, bool? active,
            int page = 1, int pageSize = 25) =>
        {
            var result = await employeeService.GetEmployeesAsync(search, department, active, page, pageSize);
            return Results.Ok(result);
        })
        .WithName("GetEmployees")
        .WithSummary("Søg i medarbejdere");

        // GET /api/v1/employees/stats
        group.MapGet("/stats", async (IEmployeeService employeeService) =>
        {
            var stats = await employeeService.GetStatsAsync();
            return Results.Ok(stats);
        })
        .WithName("GetEmployeeStats")
        .WithSummary("Nøgletal og afdelinger til brugersiden");

        // GET /api/v1/employees/{auid}
        group.MapGet("/{auid}", async (string auid, IEmployeeService employeeService) =>
        {
            var employee = await employeeService.GetByAuidAsync(auid);
            return employee is null ? Results.NotFound() : Results.Ok(employee);
        })
        .WithName("GetEmployeeByAuid")
        .WithSummary("Hent medarbejder og tildelte enheder via AUID");
    }
}
