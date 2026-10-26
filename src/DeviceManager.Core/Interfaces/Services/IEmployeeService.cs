using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for medarbejderoversigten (Users-siden).
/// Medarbejdere udledes af device_users grupperet på AUID.
/// </summary>
public interface IEmployeeService
{
    Task<PagedResult<EmployeeSummary>> GetEmployeesAsync(string? search, string? department, bool? active, int page, int pageSize);
    Task<EmployeeDetail?> GetByAuidAsync(string auid);
    Task<EmployeeStats> GetStatsAsync();
}
