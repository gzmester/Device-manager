using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.ValueObjects;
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
                     || d.SerialNumber != null && d.SerialNumber.Contains(query)
                     || d.Auid != null && d.Auid.Contains(query)
                     || d.Name != null && d.Name.Contains(query))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<IEnumerable<Itreg>> GetByStatusAsync(string status)
        => await _dbSet.Where(d => d.Status == status).ToListAsync();

    public async Task<IEnumerable<Itreg>> GetByDepartmentAsync(string department)
        => await _dbSet.Where(d => d.Department == department).ToListAsync();

    // ── Brugere ─────────────────────────────────────────────
    // Filtre vælger hvilke brugere (AUID'er) der er med, men alle brugerens
    // enheder tælles stadig med — så antal enheder altid er korrekt.

    public async Task<PagedResult<UserSummary>> GetUsersAsync(
        string? search, string? department, bool? active, int page, int pageSize)
    {
        var devices = DevicesWithUser();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var auids = DevicesWithUser()
                .Where(d => d.Auid!.Contains(search)
                         || d.Name != null && d.Name.Contains(search))
                .Select(d => d.Auid!.Trim());
            devices = devices.Where(d => auids.Contains(d.Auid!.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            var auids = DevicesWithUser()
                .Where(d => d.Department == department)
                .Select(d => d.Auid!.Trim());
            devices = devices.Where(d => auids.Contains(d.Auid!.Trim()));
        }

        if (active is not null)
        {
            var activeAuids = DevicesWithUser()
                .Where(d => d.UserActive == "yes")
                .Select(d => d.Auid!.Trim());
            devices = active.Value
                ? devices.Where(d => activeAuids.Contains(d.Auid!.Trim()))
                : devices.Where(d => !activeAuids.Contains(d.Auid!.Trim()));
        }

        var users = GroupByUser(devices);
        var total = await users.CountAsync();
        var items = await users
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Auid)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<UserSummary>(items, page, pageSize, total);
    }

    public async Task<IEnumerable<UserSummary>> GetAllUsersAsync()
        => await GroupByUser(DevicesWithUser()).ToListAsync();

    public async Task<IEnumerable<Itreg>> GetByAuidAsync(string auid)
        => await DevicesWithUser()
            .Where(d => d.Auid!.Trim() == auid.Trim())
            .OrderBy(d => d.Hostname)
            .ToListAsync();

    public async Task<IEnumerable<string>> GetDepartmentsAsync()
        => await _dbSet
            .Where(d => d.Department != null && d.Department != "")
            .Select(d => d.Department!)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();

    private IQueryable<Itreg> DevicesWithUser()
        => _dbSet.Where(d => d.Auid != null && d.Auid != "");

    private static IQueryable<UserSummary> GroupByUser(IQueryable<Itreg> devices)
        => devices
            .GroupBy(d => d.Auid!.Trim())
            .Select(g => new UserSummary
            {
                Auid = g.Key,
                Name = g.Max(d => d.Name),
                Department = g.Max(d => d.Department),
                DeviceCount = g.Count(),
                ActiveDeviceCount = g.Count(d => d.UserActive == "yes"),
                LastLogon = g.Max(d => d.UserLogon)
            });
}