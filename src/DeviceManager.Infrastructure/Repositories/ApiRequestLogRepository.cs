using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Repository for audit log af API-kald.
/// </summary>
public class ApiRequestLogRepository : Repository<ApiRequestLog>, IApiRequestLogRepository
{
    public ApiRequestLogRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<ApiRequestLog>> GetByApiKeyIdAsync(int apiKeyId)
        => await _dbSet.Where(l => l.ApiKeyId == apiKeyId)
                       .OrderByDescending(l => l.RequestedAt)
                       .ToListAsync();

    public async Task<IEnumerable<ApiRequestLog>> GetRecentAsync(int count)
        => await _dbSet.OrderByDescending(l => l.RequestedAt)
                       .Take(count)
                       .ToListAsync();
}