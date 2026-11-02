using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Specifikt repository for devices (normaliseret skema).
/// Implementerer IDeviceRepository fra Core med domæne-specifikke søgemetoder.
/// Status = seneste entry i device_status_logs; afdeling = via device_users.
/// </summary>
public class DeviceRepository : Repository<Device>, IDeviceRepository
{
    public DeviceRepository(AppDbContext context) : base(context) { }

    /// <summary>
    /// Overskriver generisk GetByIdAsync med Include af navigation properties,
    /// så devices returneres med kategori, OS, IT-afdeling, brugere og statushistorik.
    /// </summary>
    public override async Task<Device?> GetByIdAsync(int id)
        => await _dbSet
            .Include(d => d.Category)
            .Include(d => d.Os)
            .Include(d => d.ItDepartment)
            .Include(d => d.DeviceUsers).ThenInclude(u => u.Department)
            .Include(d => d.DeviceStatusLogs).ThenInclude(l => l.Status)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<Device?> GetBySerialNumberAsync(string serialNumber)
        => await _dbSet
            .Include(d => d.Category)
            .Include(d => d.Os)
            .Include(d => d.ItDepartment)
            .Include(d => d.DeviceUsers).ThenInclude(u => u.Department)
            .Include(d => d.DeviceStatusLogs).ThenInclude(l => l.Status)
            .FirstOrDefaultAsync(d => d.SerialNumber == serialNumber);

    public async Task<Device?> GetByHostnameAsync(string hostname)
        => await _dbSet
            .Include(d => d.Category)
            .Include(d => d.Os)
            .Include(d => d.ItDepartment)
            .Include(d => d.DeviceUsers).ThenInclude(u => u.Department)
            .Include(d => d.DeviceStatusLogs).ThenInclude(l => l.Status)
            .FirstOrDefaultAsync(d => d.Hostname == hostname);

    public async Task<IEnumerable<Device>> SearchAsync(string query, int page, int pageSize)
        => await _dbSet
            .Include(d => d.Category)
            .Include(d => d.DeviceUsers)
            .Include(d => d.DeviceStatusLogs).ThenInclude(l => l.Status)
            .Where(d => d.Hostname.Contains(query)
                     || d.SerialNumber.Contains(query)
                     || d.Imei != null && d.Imei.Contains(query)
                     || d.ModelName != null && d.ModelName.Contains(query)
                     || d.DeviceUsers.Any(u => u.Auid.Contains(query)))
            .OrderBy(d => d.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<IEnumerable<Device>> GetByStatusAsync(string status)
        => await _dbSet
            .Include(d => d.DeviceStatusLogs).ThenInclude(l => l.Status)
            .Where(d => d.DeviceStatusLogs
                .Any(l => l.Status.Name == status && l.Date == d.DeviceStatusLogs.Max(m => m.Date)))
            .OrderBy(d => d.Id)
            .ToListAsync();

    public async Task<IEnumerable<Device>> GetByDepartmentAsync(string department)
        => await _dbSet
            .Include(d => d.DeviceUsers).ThenInclude(u => u.Department)
            .Where(d => d.DeviceUsers
                .Any(u => u.Department != null && u.Department.Name == department))
            .OrderBy(d => d.Id)
            .ToListAsync();

    /// <summary>
    /// Alle devices med kategori, brugere og statushistorik — kun til læsning (rapporter).
    /// AsSplitQuery undgår at join'et eksploderer i antal rækker.
    /// </summary>
    public async Task<IEnumerable<Device>> GetAllForReportsAsync()
        => await _dbSet
            .AsNoTracking()
            .AsSplitQuery()
            .Include(d => d.Category)
            .Include(d => d.DeviceUsers)
            .Include(d => d.DeviceStatusLogs).ThenInclude(l => l.Status)
            .ToListAsync();

    public async Task AddStatusLogAsync(int deviceId, string status)
    {
        var statusEntity = await _context.Statuses
            .FirstOrDefaultAsync(s => s.Name == status)
            ?? throw new ValidationException(new Dictionary<string, string[]>
            {
                ["status"] = [$"Ukendt status: '{status}'"]
            });

        _context.DeviceStatusLogs.Add(new DeviceStatusLog
        {
            DeviceId = deviceId,
            StatusId = statusEntity.Id,
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }
}