using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Repository for audit log af API-kald.
/// </summary>
public interface IApiRequestLogRepository : IRepository<ApiRequestLog>
{
    Task<IEnumerable<ApiRequestLog>> GetByApiKeyIdAsync(int apiKeyId);
    Task<IEnumerable<ApiRequestLog>> GetRecentAsync(int count);
}