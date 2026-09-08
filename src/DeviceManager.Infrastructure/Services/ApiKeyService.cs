using System.Security.Cryptography;
using System.Text;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IApiKeyService.
/// Håndterer oprettelse, validering og deaktivering af API-nøgler.
/// Nøgler hashes med SHA-256, prefix gemmes separat for hurtigt opslag.
/// </summary>
public class ApiKeyService : IApiKeyService
{
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly IRoleRepository _roleRepository;

    public ApiKeyService(IApiKeyRepository apiKeyRepository, IRoleRepository roleRepository)
    {
        _apiKeyRepository = apiKeyRepository;
        _roleRepository = roleRepository;
    }

    public async Task<ApiKey> CreateAsync(int roleId, string? description, DateTime? expiresAt)
    {
        // Generer API-nøgle med prefix "tbx_"
        var rawKey = $"tbx_{Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("/", "_").Replace("+", "-")[..20]}";
        var prefix = rawKey[..8];
        var hash = ComputeSha256Hash(rawKey);

        var apiKey = new ApiKey
        {
            KeyPrefix = prefix,
            KeyHash = hash,
            RoleId = roleId,
            Description = description,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            IsActive = true
        };

        return await _apiKeyRepository.AddAsync(apiKey);
    }

    public async Task<ApiKey?> ValidateAsync(string rawApiKey)
    {
        var prefix = rawApiKey[..8];
        var hash = ComputeSha256Hash(rawApiKey);

        var apiKey = await _apiKeyRepository.GetByKeyPrefixAsync(prefix);
        if (apiKey is null || !apiKey.IsActive) return null;
        if (apiKey.ExpiresAt.HasValue && apiKey.ExpiresAt < DateTime.UtcNow) return null;
        if (apiKey.KeyHash != hash) return null;

        return apiKey;
    }

    public async Task DeactivateAsync(int id)
        => await _apiKeyRepository.DeactivateAsync(id);

    public async Task<IEnumerable<ApiKey>> GetAllAsync()
        => await _apiKeyRepository.GetAllAsync();

    private static string ComputeSha256Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}