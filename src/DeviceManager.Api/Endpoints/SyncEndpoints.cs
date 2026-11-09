using DeviceManager.Api.Configuration;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Endpoints for simuleret Intune-/Azure AD-synkronisering.
/// ⚠️ Servicesne er simuleret mod lokal DB (devicemanager_rasmus) — interfaces er
/// identiske med rigtige Graph-implementeringer, så de kan byttes ud 1:1 senere.
/// Alle endpoints kræver admin (JWT eller API-nøgle) — sync skriver til databasen.
/// </summary>
public static class SyncEndpoints
{
    public static void MapSyncEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/sync")
                       .WithTags("Sync")
                       .RequireAuthorization(AuthPolicies.Admin)
                       .WithOpenApi();

        // GET /api/v1/sync/intune/serial/{serialNumber}
        group.MapGet("/intune/serial/{serialNumber}", async (
            string serialNumber, IIntuneSyncService syncService) =>
        {
            var result = await syncService.SyncDeviceBySerialNumberAsync(serialNumber);
            return Results.Ok(result);
        })
        .WithName("SyncIntuneDevice")
        .WithSummary("Simuleret Intune-sync for ét serienummer");

        // POST /api/v1/sync/intune/all
        group.MapPost("/intune/all", async (IIntuneSyncService syncService) =>
        {
            var result = await syncService.SyncAllDevicesAsync();
            return Results.Ok(result);
        })
        .WithName("SyncIntuneAll")
        .WithSummary("Simuleret Intune-sync af ALLE devices (batch)");

        // GET /api/v1/sync/azure/serial/{serialNumber}
        group.MapGet("/azure/serial/{serialNumber}", async (
            string serialNumber, IAzureSyncService syncService) =>
        {
            var result = await syncService.SyncDeviceBySerialNumberAsync(serialNumber);
            return Results.Ok(result);
        })
        .WithName("SyncAzureDevice")
        .WithSummary("Simuleret Azure AD-sync for ét serienummer");

        // POST /api/v1/sync/azure/all
        group.MapPost("/azure/all", async (IAzureSyncService syncService) =>
        {
            var result = await syncService.SyncAllDevicesAsync();
            return Results.Ok(result);
        })
        .WithName("SyncAzureAll")
        .WithSummary("Simuleret Azure AD-sync af ALLE devices (batch)");
    }
}