using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Generisk repository-interface for CRUD-operationer.
/// Clean Architecture: Core definerer interfacet, Infrastructure implementerer den.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}