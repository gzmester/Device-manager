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
        var group = app.MapGroup("/api/v1/apikeys")
                       .WithTags("API Keys")
                       .WithOpenApi();

        // GET /api/v1/apikeys
        group.MapGet("/", async (IApiKeyService apiKeyService) =>
        {
            var keys = await apiKeyService.GetAllAsync();
            return Results.Ok(keys);
        })
        .WithName("GetApiKeys")
        .WithSummary("Hent alle API-nøgler");

        // POST /api/v1/apikeys
        group.MapPost("/", async (
            CreateApiKeyRequest request, IApiKeyService apiKeyService) =>
        {
            var key = await apiKeyService.CreateAsync(
                request.RoleId, request.Description, request.ExpiresAt);
            return Results.Created($"/api/v1/apikeys/{key.Id}", key);
        })
        .WithName("CreateApiKey")
        .WithSummary("Opret ny API-nøgle");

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