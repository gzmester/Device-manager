using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for API-nøgle administration (opret, roter, deaktiver).
/// Kun tilgængelig for admin-rolle.
/// </summary>
public interface IApiKeyService
{
    Task<(ApiKey Key, string RawKey)> CreateAsync(int roleId, string? description, DateTime? expiresAt);
    Task<(ApiKey Key, string RawKey)> RotateAsync(int id);
    Task<ApiKey?> ValidateAsync(string rawApiKey);
    Task DeactivateAsync(int id);
    Task<IEnumerable<ApiKey>> GetAllAsync();
    Task<ApiKey?> GetByIdAsync(int id);
}