namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// En bruger samlet fra itreg — én række pr. AUID.
/// Der findes ingen bruger-tabel; brugere udledes af enhedernes brugerfelter.
/// </summary>
public class UserSummary
{
    public string Auid { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Department { get; set; }
    public int DeviceCount { get; set; }
    public int ActiveDeviceCount { get; set; }
    public DateTime? LastLogon { get; set; }
    public bool IsActive => ActiveDeviceCount > 0;
}
