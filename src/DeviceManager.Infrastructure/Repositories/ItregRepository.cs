using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Specifikt repository for itreg-enheder.
/// Implementerer IItregRepository fra Core med domæne-specifikke søgemetoder.
/// </summary>
public class ItregRepository : Repository<Itreg>, IItregRepository
{
    public ItregRepository(AppDbContext context) : base(context) { }

    public async Task<Itreg?> GetBySerialNumberAsync(string serialNumber)
        => await _dbSet.FirstOrDefaultAsync(d => d.SerialNumber == serialNumber);

    public async Task<Itreg?> GetByHostnameAsync(string hostname)
        => await _dbSet.FirstOrDefaultAsync(d => d.Hostname == hostname);

    public async Task<IEnumerable<Itreg>> SearchAsync(string query, int page, int pageSize)
        => await _dbSet
            .Where(d => d.Hostname.Contains(query)
                     || d.SerialNumber.Contains(query)
                     || d.Auid != null && d.Auid.Contains(query)
                     || d.Name != null && d.Name.Contains(query))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<IEnumerable<Itreg>> GetByStatusAsync(string status)
        => await _dbSet.Where(d => d.Status == status).ToListAsync();

    public async Task<IEnumerable<Itreg>> GetByDepartmentAsync(string department)
        => await _dbSet.Where(d => d.Department == department).ToListAsync();
}