using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for API-nøgle administration (opret, roter, deaktiver).
/// Kun tilgængelig for admin-rolle.
/// </summary>
public interface IApiKeyService
{
    Task<ApiKey> CreateAsync(int roleId, string? description, DateTime? expiresAt);
    Task<ApiKey?> ValidateAsync(string rawApiKey);
    Task DeactivateAsync(int id);
    Task<IEnumerable<ApiKey>> GetAllAsync();
}