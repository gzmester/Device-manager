using DeviceManager.Api.Configuration;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for systemkonfiguration (settings).
/// </summary>
public static class SettingEndpoints
{
    public static void MapSettingEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/settings")
                       .WithTags("Settings")
                       .WithOpenApi();

        // GET /api/v1/settings
        group.MapGet("/", async (ISettingService settingService) =>
        {
            var settings = await settingService.GetAllAsync();
            return Results.Ok(settings);
        })
        .WithName("GetSettings")
        .WithSummary("Hent alle indstillinger");

        // GET /api/v1/settings/{key}
        group.MapGet("/{key}", async (string key, ISettingService settingService) =>
        {
            var value = await settingService.GetValueAsync(key);
            return value is null ? Results.NotFound() : Results.Ok(new { key, value });
        })
        .WithName("GetSettingByKey")
        .WithSummary("Hent indstilling via key");

        // PUT /api/v1/settings/{key} — opdatér eksisterende
        group.MapPut("/{key}", async (
            string key, UpdateSettingRequest request, ISettingService settingService) =>
        {
            await settingService.SetValueAsync(key, request.Value);
            return Results.NoContent();
        })
        .WithName("UpdateSetting")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary("Opdater indstilling");

        // POST /api/v1/settings — upsert (opret eller opdatér)
        group.MapPost("/", async (
            UpsertSettingRequest request, ISettingService settingService) =>
        {
            var setting = await settingService.UpsertAsync(request.Key, request.Value, request.Description);
            return Results.Ok(setting);
        })
        .WithName("UpsertSetting")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary("Opret eller opdatér indstilling (upsert)");

        // DELETE /api/v1/settings/{key}
        group.MapDelete("/{key}", async (string key, ISettingService settingService) =>
        {
            await settingService.DeleteAsync(key);
            return Results.NoContent();
        })
        .WithName("DeleteSetting")
        .RequireAuthorization(AuthPolicies.Admin)
        .WithSummary("Slet indstilling");
    }
}

/// <summary>
/// Request DTO for opdatering af setting.
/// </summary>
public record UpdateSettingRequest(string Value);

/// <summary>
/// Request DTO for upsert af setting.
/// </summary>
public record UpsertSettingRequest(string Key, string Value, string? Description);