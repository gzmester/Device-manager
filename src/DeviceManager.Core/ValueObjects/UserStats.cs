namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// Nøgletal til KPI-kortene på brugersiden.
/// </summary>
public class UserStats
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int MultiDeviceUsers { get; set; }
    public int InactiveUsers { get; set; }
    public IEnumerable<string> Departments { get; set; } = [];
}
