using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Generisk repository for lookup-entiteter (Category, DeviceOs, Department, ItDepartment, Status).
/// Implementerer ILookupRepository — bruges af generiske LookupEndpoints.
/// </summary>
public class LookupRepository<T> : ILookupRepository<T> where T : class, ILookupEntity, new()
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public LookupRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.OrderBy(e => e.Name).ToListAsync();

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is not null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}