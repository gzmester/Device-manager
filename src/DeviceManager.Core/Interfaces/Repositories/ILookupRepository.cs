using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Generisk repository-interface for lookup-entiteter (Category, DeviceOs, Status...).
/// Implementeres af Infrastructure.LookupRepository&lt;T&gt;.
/// </summary>
public interface ILookupRepository<T> where T : class, ILookupEntity, new()
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}