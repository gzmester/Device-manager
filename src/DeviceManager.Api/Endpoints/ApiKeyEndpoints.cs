using DeviceManager.Api.Configuration;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// Minimal API endpoints for API-nøgle administration.
/// Kun tilgængelig for admin-rolle.
/// </summary>
public static class ApiKeyEndpoints
{
    public static void MapApiKeyEndpoints(this WebApplication app)
    {
        // Kun admin — ellers kunne enhver indlogget oprette en admin-nøgle til sig selv
        var group = app.MapGroup("/api/v1/apikeys")
                       .WithTags("API Keys")
                       .RequireAuthorization(AuthPolicies.Admin)
                       .WithOpenApi();

        // GET /api/v1/apikeys
        group.MapGet("/", async (IApiKeyService apiKeyService) =>
        {
            var keys = await apiKeyService.GetAllAsync();
            return Results.Ok(keys);
        })
        .WithName("GetApiKeys")
        .WithSummary("Hent alle API-nøgler");

        // GET /api/v1/apikeys/{id}
        group.MapGet("/{id:int}", async (int id, IApiKeyService apiKeyService) =>
        {
            var key = await apiKeyService.GetByIdAsync(id);
            return key is null ? Results.NotFound() : Results.Ok(key);
        })
        .WithName("GetApiKeyById")
        .WithSummary("Hent API-nøgle via ID");

        // POST /api/v1/apikeys — returnerer rawKey KUN ÉN gang
        group.MapPost("/", async (
            CreateApiKeyRequest request, IApiKeyService apiKeyService) =>
        {
            var (key, rawKey) = await apiKeyService.CreateAsync(
                request.RoleId, request.Description, request.ExpiresAt);
            return Results.Created($"/api/v1/apikeys/{key.Id}", new
            {
                key = key,
                apiKey = rawKey  // ⚠️ Vis kun denne gang — hash gemmes i DB
            });
        })
        .WithName("CreateApiKey")
        .WithSummary("Opret ny API-nøgle (raw-nøgle returneres kun én gang)");

        // POST /api/v1/apikeys/{id}/rotate — deaktivér gammel + generér ny
        group.MapPost("/{id:int}/rotate", async (
            int id, IApiKeyService apiKeyService) =>
        {
            var (key, rawKey) = await apiKeyService.RotateAsync(id);
            return Results.Ok(new
            {
                key = key,
                apiKey = rawKey  // ⚠️ Vis kun denne gang
            });
        })
        .WithName("RotateApiKey")
        .WithSummary("Rotér API-nøgle (deaktivér gammel + generér ny)");

        // DELETE /api/v1/apikeys/{id}
        group.MapDelete("/{id:int}", async (
            int id, IApiKeyService apiKeyService) =>
        {
            await apiKeyService.DeactivateAsync(id);
            return Results.NoContent();
        })
        .WithName("DeactivateApiKey")
        .WithSummary("Deaktiver API-nøgle");
    }
}

/// <summary>
/// Request DTO for oprettelse af API-nøgle.
/// </summary>
public record CreateApiKeyRequest(int RoleId, string? Description, DateTime? ExpiresAt);