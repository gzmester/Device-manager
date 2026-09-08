using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Repository for API-nøgler med prefix-baseret opslag.
/// </summary>
public interface IApiKeyRepository : IRepository<ApiKey>
{
    Task<ApiKey?> GetByKeyPrefixAsync(string prefix);
    Task<IEnumerable<ApiKey>> GetByRoleIdAsync(int roleId);
    Task DeactivateAsync(int id);
}