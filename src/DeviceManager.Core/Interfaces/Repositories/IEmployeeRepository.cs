using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Læser medarbejdere (AUID'er) og deres enheder ud fra device_users.
/// </summary>
public interface IEmployeeRepository
{
    Task<IReadOnlyList<EmployeeDevice>> GetAllAssignmentsAsync();
    Task<IReadOnlyList<EmployeeDevice>> GetAssignmentsByAuidAsync(string auid);
    Task<IEnumerable<string>> GetDepartmentNamesAsync();
}
