using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for enhedsoperationer (itreg).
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
            var result = search is not null
                ? await deviceService.SearchAsync(search, page, pageSize)
                : await deviceService.SearchAsync("", page, pageSize);
            return Results.Ok(result);
        })
        .WithName("GetDevices")
        .WithSummary("Søg i enheder");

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

        // POST /api/v1/devices
        group.MapPost("/", async (
            Itreg device, IDeviceService deviceService) =>
        {
            var created = await deviceService.CreateAsync(device);
            return Results.Created($"/api/v1/devices/{created.Id}", created);
        })
        .WithName("CreateDevice")
        .WithSummary("Opret ny enhed");

        // PUT /api/v1/devices/{id}
        group.MapPut("/{id:int}", async (
            int id, Itreg device, IDeviceService deviceService) =>
        {
            var existing = await deviceService.GetByIdAsync(id);
            if (existing is null) return Results.NotFound();

            device.Id = id;
            await deviceService.UpdateAsync(device);
            return Results.NoContent();
        })
        .WithName("UpdateDevice")
        .WithSummary("Opdater enhed");

        // PATCH /api/v1/devices/{id}/status
        group.MapPatch("/{id:int}/status", async (
            int id, UpdateStatusRequest request, IDeviceService deviceService) =>
        {
            await deviceService.UpdateStatusAsync(id, request.Status);
            return Results.NoContent();
        })
        .WithName("UpdateDeviceStatus")
        .WithSummary("Opdater enhedsstatus");

        // DELETE /api/v1/devices/{id}
        group.MapDelete("/{id:int}", async (
            int id, IDeviceService deviceService) =>
        {
            await deviceService.DeleteAsync(id);
            return Results.NoContent();
        })
        .WithName("DeleteDevice")
        .WithSummary("Slet enhed");
    }
}

/// <summary>
/// Request DTO for status-opdatering.
/// </summary>
public record UpdateStatusRequest(string Status);