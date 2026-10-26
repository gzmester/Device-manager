namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// En medarbejder med alle tildelte enheder.
/// </summary>
public class EmployeeDetail
{
    public EmployeeSummary Employee { get; set; } = new();
    public IEnumerable<EmployeeDevice> Devices { get; set; } = [];
}
