using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Repository for API-nøgler med prefix-baseret opslag.
/// </summary>
public class ApiKeyRepository : Repository<ApiKey>, IApiKeyRepository
{
    public ApiKeyRepository(AppDbContext context) : base(context) { }

    public async Task<ApiKey?> GetByKeyPrefixAsync(string prefix)
        => await _dbSet.FirstOrDefaultAsync(k => k.KeyPrefix == prefix && k.IsActive == true);

    public async Task<IEnumerable<ApiKey>> GetByRoleIdAsync(int roleId)
        => await _dbSet.Where(k => k.RoleId == roleId).ToListAsync();

    public async Task DeactivateAsync(int id)
    {
        var key = await GetByIdAsync(id);
        if (key is not null)
        {
            key.IsActive = false;
            await UpdateAsync(key);
        }
    }
}