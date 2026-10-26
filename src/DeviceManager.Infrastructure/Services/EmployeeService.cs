using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IEmployeeService.
/// Henter alle tildelinger (~4000 rækker) og grupperer pr. AUID i hukommelsen —
/// enkelt og hurtigt nok ved denne datamængde.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private const int MaxPageSize = 100;
    private const string ActiveStatus = "Aktiv";

    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<EmployeeSummary>> GetEmployeesAsync(
        string? search, string? department, bool? active, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var assignments = await _employeeRepository.GetAllAssignmentsAsync();

        // Filtre vælger hvilke medarbejdere der er med — afdeling matcher hvis
        // bare én af medarbejderens enheder hører til den.
        IEnumerable<EmployeeSummary> query = GroupByEmployee(assignments);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Auid.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(department))
        {
            var auids = assignments.Where(a => a.Department == department).Select(a => a.Auid).ToHashSet();
            query = query.Where(e => auids.Contains(e.Auid));
        }

        if (active is not null)
            query = query.Where(e => e.IsActive == active.Value);

        var filtered = query.OrderBy(e => e.Auid).ToList();
        var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<EmployeeSummary>(items, page, pageSize, filtered.Count);
    }

    public async Task<EmployeeDetail?> GetByAuidAsync(string auid)
    {
        var devices = await _employeeRepository.GetAssignmentsByAuidAsync(auid);
        if (devices.Count == 0)
            return null;

        return new EmployeeDetail
        {
            Employee = Summarize(devices[0].Auid, devices),
            Devices = devices
        };
    }

    public async Task<EmployeeStats> GetStatsAsync()
    {
        var employees = GroupByEmployee(await _employeeRepository.GetAllAssignmentsAsync());

        return new EmployeeStats
        {
            TotalEmployees = employees.Count,
            ActiveEmployees = employees.Count(e => e.IsActive),
            InactiveEmployees = employees.Count(e => !e.IsActive),
            MultiDeviceEmployees = employees.Count(e => e.DeviceCount > 1),
            Departments = await _employeeRepository.GetDepartmentNamesAsync()
        };
    }

    private static List<EmployeeSummary> GroupByEmployee(IEnumerable<EmployeeDevice> assignments)
        => assignments
            .GroupBy(a => a.Auid, StringComparer.OrdinalIgnoreCase)
            .Select(g => Summarize(g.Key, g.ToList()))
            .ToList();

    private static EmployeeSummary Summarize(string auid, IReadOnlyCollection<EmployeeDevice> devices) => new()
    {
        Auid = auid,
        // Hyppigste afdeling blandt medarbejderens enheder
        Department = devices
            .Where(d => !string.IsNullOrWhiteSpace(d.Department))
            .GroupBy(d => d.Department)
            .OrderByDescending(g => g.Count()).ThenBy(g => g.Key)
            .Select(g => g.Key)
            .FirstOrDefault(),
        DeviceCount = devices.Count,
        ActiveDeviceCount = devices.Count(d => d.Status == ActiveStatus),
        LastDeviceLogon = devices.Max(d => d.DeviceLogon)
    };
}
