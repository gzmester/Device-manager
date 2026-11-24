using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.ValueObjects;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Flad projektion af alle enheder til AI-søgningen — én forespørgsel, kun læsning.
/// Nuværende status = seneste statuslog, nuværende afdeling = seneste tildeling
/// (samme regler som EmployeeRepository og frontenden).
/// </summary>
public class DeviceFactRepository : IDeviceFactRepository
{
    private readonly AppDbContext _context;

    public DeviceFactRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DeviceFact>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Devices
            .AsNoTracking()
            .Select(d => new DeviceFact
            {
                Id = d.Id,
                Hostname = d.Hostname,
                ModelName = d.ModelName,
                Category = d.Category != null ? d.Category.Name : null,
                Os = d.Os != null ? d.Os.Name : null,
                ItDepartment = d.ItDepartment != null ? d.ItDepartment.Name : null,
                Department = d.DeviceUsers
                    .OrderByDescending(u => u.AssignedDate).ThenByDescending(u => u.Id)
                    .Select(u => u.Department != null ? u.Department.Name : null)
                    .FirstOrDefault(),
                Status = d.DeviceStatusLogs
                    .OrderByDescending(l => l.Date).ThenByDescending(l => l.Id)
                    .Select(l => l.Status.Name)
                    .FirstOrDefault(),
                HasOwner = d.DeviceUsers.Any(u => u.Auid != ""),
                BssDate = d.BssDate,
                Registration = d.Registration,
                Warranty = d.Warranty,
                DeviceLogon = d.DeviceLogon
            })
            .ToListAsync(cancellationToken);
}
