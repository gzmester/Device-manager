using System.Security.Cryptography;
using System.Text;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IApiKeyService.
/// Håndterer oprettelse, rotering, validering og deaktivering af API-nøgler.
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

    public async Task<(ApiKey Key, string RawKey)> CreateAsync(int roleId, string? description, DateTime? expiresAt)
    {
        // Valider at rolle eksisterer
        _ = await _roleRepository.GetByIdAsync(roleId)
            ?? throw new NotFoundException(nameof(Role), roleId);

        var (apiKey, rawKey) = GenerateKey(roleId, description, expiresAt);
        return (await _apiKeyRepository.AddAsync(apiKey), rawKey);
    }

    public async Task<(ApiKey Key, string RawKey)> RotateAsync(int id)
    {
        var existing = await _apiKeyRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ApiKey), id);

        // Deaktivér gammel nøgle og generér ny med samme rolle/udløb
        existing.IsActive = false;
        await _apiKeyRepository.UpdateAsync(existing);

        var (apiKey, rawKey) = GenerateKey(existing.RoleId, existing.Description, existing.ExpiresAt);
        return (await _apiKeyRepository.AddAsync(apiKey), rawKey);
    }

    private static (ApiKey Key, string RawKey) GenerateKey(int roleId, string? description, DateTime? expiresAt)
    {
        var rawKey = $"tbx_{Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("/", "_").Replace("+", "-")[..20]}";

        var apiKey = new ApiKey
        {
            KeyPrefix = rawKey[..8],
            KeyHash = ComputeSha256Hash(rawKey),
            RoleId = roleId,
            Description = description,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            IsActive = true
        };

        return (apiKey, rawKey);
    }

    public async Task<ApiKey?> ValidateAsync(string rawApiKey)
    {
        var prefix = rawApiKey[..8];
        var hash = ComputeSha256Hash(rawApiKey);

        var apiKey = await _apiKeyRepository.GetByKeyPrefixAsync(prefix);
        if (apiKey is null || apiKey.IsActive != true) return null;
        if (apiKey.ExpiresAt.HasValue && apiKey.ExpiresAt < DateTime.UtcNow) return null;
        if (apiKey.KeyHash != hash) return null;

        return apiKey;
    }

    public async Task DeactivateAsync(int id)
    {
        var key = await _apiKeyRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ApiKey), id);
        await _apiKeyRepository.DeactivateAsync(key.Id);
    }

    public async Task<IEnumerable<ApiKey>> GetAllAsync()
        => await _apiKeyRepository.GetAllAsync();

    public async Task<ApiKey?> GetByIdAsync(int id)
        => await _apiKeyRepository.GetByIdAsync(id);

    private static string ComputeSha256Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}