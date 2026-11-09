using DeviceManager.Api.Configuration;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for enhedsoperationer (devices).
/// Demonstrerer Clean Architecture: endpoints kalder kun services via interfaces.
/// </summary>
public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/devices")
                       .WithTags("Devices")
                       .WithOpenApi();

        // GET /api/v1/devices?search=&page=1&pageSize=25
        group.MapGet("/", async (
            IDeviceService deviceService,
            string? search, int page = 1, int pageSize = 25) =>
        {
            var result = await deviceService.SearchAsync(search ?? "", page, pageSize);
            return Results.Ok(result);
        })
        .WithName("GetDevices")
        .WithSummary("Søg i enheder (pagineret)");

        // GET /api/v1/devices/stats — OBS: skal ligge FØR /{id:int} (ruteflitk)
        group.MapGet("/stats", async (IDeviceRepository deviceRepository) =>
        {
            var devices = await deviceRepository.GetAllAsync();
            var stats = new
            {
                totalDevices = devices.Count(),
                activeDevices = devices.Count(d => d.DeviceActive == true),
                byCategory = devices.GroupBy(d => d.Category?.Name ?? "Ikke sat")
                                    .Select(g => new { category = g.Key, count = g.Count() })
                                    .OrderByDescending(x => x.count),
                currentStatus = devices.GroupBy(d => d.DeviceStatusLogs
                                            .OrderByDescending(l => l.Date).FirstOrDefault()?.Status?.Name ?? "Ukendt")
                                       .Select(g => new { status = g.Key, count = g.Count() })
                                       .OrderByDescending(x => x.count)
            };
            return Results.Ok(stats);
        })
        .WithName("GetDeviceStats")
        .WithSummary("Statistik over enheder (kategori, status, aktiv)");

        // GET /api/v1/devices/{id}
        group.MapGet("/{id:int}", async (
            int id, IDeviceService deviceService) =>
        {
            var device = await deviceService.GetByIdAsync(id);
            return device is null ? Results.NotFound() : Results.Ok(device);
        })
        .WithName("GetDeviceById")
        .WithSummary("Hent enhed via ID");

        // GET /api/v1/devices/serial/{serialNumber}
        group.MapGet("/serial/{serialNumber}", async (
            string serialNumber, IDeviceService deviceService) =>
        {
            var device = await deviceService.GetBySerialNumberAsync(serialNumber);
            return device is null ? Results.NotFound() : Results.Ok(device);
        })
        .WithName("GetDeviceBySerial")
        .WithSummary("Hent enhed via serienummer");

        // GET /api/v1/devices/hostname/{hostname}
        group.MapGet("/hostname/{hostname}", async (
            string hostname, IDeviceService deviceService) =>
        {
            var device = await deviceService.GetByHostnameAsync(hostname);
            return device is null ? Results.NotFound() : Results.Ok(device);
        })
        .WithName("GetDeviceByHostname")
        .WithSummary("Hent enhed via hostname");

        // GET /api/v1/devices/status/{status}
        group.MapGet("/status/{status}", async (
            string status, IDeviceService deviceService) =>
        {
            var devices = await deviceService.GetByStatusAsync(status);
            return Results.Ok(new { status, total = devices.Count(), devices });
        })
        .WithName("GetDevicesByStatus")
        .WithSummary("Hent enheder via status (fx Aktiv, Til_Refurb)");

        // GET /api/v1/devices/department/{department}
        group.MapGet("/department/{department}", async (
            string department, IDeviceService deviceService) =>
        {
            var devices = await deviceService.GetByDepartmentAsync(department);
            return Results.Ok(new { department, total = devices.Count(), devices });
        })
        .WithName("GetDevicesByDepartment")
        .WithSummary("Hent enheder tildelt en afdeling");

        // GET /api/v1/devices/auid/{auid} — enheder tilknyttet en bruger
        group.MapGet("/auid/{auid}", async (
            string auid, IDeviceRepository deviceRepository) =>
        {
            var devices = await deviceRepository.GetAllAsync();
            var userDevices = devices.Where(d => d.DeviceUsers.Any(u => u.Auid == auid)).ToList();
            return Results.Ok(new { auid, total = userDevices.Count, devices = userDevices });
        })
        .WithName("GetDevicesByAuid")
        .WithSummary("Hent enheder tildelt en bruger (AUID)");

        // GET /api/v1/devices/{id}/users — tildelingshistorik
        group.MapGet("/{id:int}/users", async (
            int id, IDeviceRepository deviceRepository) =>
        {
            var device = await deviceRepository.GetByIdAsync(id);
            if (device is null) return Results.NotFound();
            var users = device.DeviceUsers.OrderByDescending(u => u.AssignedDate).ToList();
            return Results.Ok(new { deviceId = id, total = users.Count, users });
        })
        .WithName("GetDeviceUsers")
        .WithSummary("Hent bruger-tildelinger for enhed");

        // GET /api/v1/devices/{id}/statuslogs — statushistorik
        group.MapGet("/{id:int}/statuslogs", async (
            int id, IDeviceRepository deviceRepository) =>
        {
            var device = await deviceRepository.GetByIdAsync(id);
            if (device is null) return Results.NotFound();
            var logs = device.DeviceStatusLogs.OrderByDescending(l => l.Date).ToList();
            return Results.Ok(new { deviceId = id, total = logs.Count, logs });
        })
        .WithName("GetDeviceStatusLogs")
        .WithSummary("Hent statushistorik for enhed");

        // POST /api/v1/devices
        group.MapPost("/", async (
            Device device, IDeviceService deviceService) =>
        {
            var created = await deviceService.CreateAsync(device);
            return Results.Created($"/api/v1/devices/{created.Id}", created);
        })
        .WithName("CreateDevice")
        .RequireAuthorization(AuthPolicies.Manager)
        .WithSummary("Opret ny enhed");

        // PUT /api/v1/devices/{id}
        group.MapPut("/{id:int}", async (
            int id, Device device, IDeviceService deviceService) =>
        {
            var existing = await deviceService.GetByIdAsync(id);
            if (existing is null) return Results.NotFound();

            // Opdater felter på den trackede entity — undgå EF tracking-konflikt
            existing.Hostname = device.Hostname;
            existing.SerialNumber = device.SerialNumber;
            existing.Imei = device.Imei;
            existing.ModelName = device.ModelName;
            existing.DeviceActive = device.DeviceActive;
            existing.CategoryId = device.CategoryId;
            existing.OsId = device.OsId;
            existing.ItDepartmentId = device.ItDepartmentId;
            existing.Comment = device.Comment;
            existing.Registration = device.Registration;
            existing.BssDate = device.BssDate;
            existing.Warranty = device.Warranty;
            existing.DeviceLogon = device.DeviceLogon;

            await deviceService.UpdateAsync(existing);
            return Results.NoContent();
        })
        .WithName("UpdateDevice")
        .RequireAuthorization(AuthPolicies.Manager)
        .WithSummary("Opdater enhed");

        // PATCH /api/v1/devices/{id}/status
        group.MapPatch("/{id:int}/status", async (
            int id, UpdateStatusRequest request, IDeviceService deviceService) =>
        {
            await deviceService.UpdateStatusAsync(id, request.Status);
            return Results.NoContent();
        })
        .WithName("UpdateDeviceStatus")
        .RequireAuthorization(AuthPolicies.Manager)
        .WithSummary("Opdater enhedsstatus (tilføjer til statushistorik)");

        // DELETE /api/v1/devices/{id}
        group.MapDelete("/{id:int}", async (
            int id, IDeviceService deviceService) =>
        {
            await deviceService.DeleteAsync(id);
            return Results.NoContent();
        })
        .WithName("DeleteDevice")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary("Slet enhed");
    }
}

/// <summary>
/// Request DTO for status-opdatering.
/// </summary>
public record UpdateStatusRequest(string Status);