namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// Nøgletal til KPI-kortene på brugersiden.
/// </summary>
public class EmployeeStats
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int InactiveEmployees { get; set; }
    public int MultiDeviceEmployees { get; set; }
    public IEnumerable<string> Departments { get; set; } = [];
}
