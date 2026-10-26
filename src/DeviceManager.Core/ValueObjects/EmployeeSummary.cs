namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// En medarbejder samlet fra device_users — én række pr. AUID.
/// Medarbejdere har ingen egen tabel; de udledes af enhedstildelingerne.
/// (Ikke at forveksle med User, som er login-konti.)
/// </summary>
public class EmployeeSummary
{
    public string Auid { get; set; } = string.Empty;
    public string? Department { get; set; }
    public int DeviceCount { get; set; }
    public int ActiveDeviceCount { get; set; }
    public DateTime? LastDeviceLogon { get; set; }
    public bool IsActive => ActiveDeviceCount > 0;
}
