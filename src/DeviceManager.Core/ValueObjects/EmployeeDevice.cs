namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// En enhed tildelt en medarbejder (device_users + devices), fladet ud til visning.
/// Status er den seneste post i device_status_logs.
/// </summary>
public class EmployeeDevice
{
    public string Auid { get; set; } = string.Empty;
    public int DeviceId { get; set; }
    public string Hostname { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? ModelName { get; set; }
    public string? Category { get; set; }
    public string? Os { get; set; }
    public string? Department { get; set; }
    public string? Status { get; set; }
    public DateTime? DeviceLogon { get; set; }
}
