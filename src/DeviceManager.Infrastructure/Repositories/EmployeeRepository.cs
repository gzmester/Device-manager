using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.ValueObjects;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Læser medarbejdere og deres enheder fra device_users (+ devices, statuslog og lookups).
/// Én række pr. tildeling, fladet ud — grupperingen pr. AUID sker i EmployeeService.
/// </summary>
public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<EmployeeDevice>> GetAllAssignmentsAsync()
        => await Project(_context.DeviceUsers.Where(u => u.Auid != "")).ToListAsync();

    public async Task<IReadOnlyList<EmployeeDevice>> GetAssignmentsByAuidAsync(string auid)
        => await Project(_context.DeviceUsers.Where(u => u.Auid.Trim() == auid.Trim()))
            .OrderBy(d => d.Hostname)
            .ToListAsync();

    public async Task<IEnumerable<string>> GetDepartmentNamesAsync()
        => await _context.Departments
            .Select(d => d.Name)
            .Where(n => n != "")
            .OrderBy(n => n)
            .ToListAsync();

    private static IQueryable<EmployeeDevice> Project(IQueryable<DeviceUser> assignments)
        => assignments.AsNoTracking().Select(u => new EmployeeDevice
        {
            Auid = u.Auid.Trim(),
            DeviceId = u.DeviceId,
            Hostname = u.Device.Hostname,
            SerialNumber = u.Device.SerialNumber,
            ModelName = u.Device.ModelName,
            Category = u.Device.Category != null ? u.Device.Category.Name : null,
            Os = u.Device.Os != null ? u.Device.Os.Name : null,
            Department = u.Department != null ? u.Department.Name : null,
            // Nuværende status = seneste post i statusloggen
            Status = u.Device.DeviceStatusLogs
                .OrderByDescending(l => l.Date).ThenByDescending(l => l.Id)
                .Select(l => l.Status.Name)
                .FirstOrDefault(),
            DeviceLogon = u.Device.DeviceLogon
        });
}
