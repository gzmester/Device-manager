namespace DeviceManager.Core.Entities;

using System.Text.Json.Serialization;

/// <summary>
/// Lookup-tabel for enheds-OS (Windows, macOS, iOS, Android...).
/// Navngivet DeviceOs for at undgå kollision med System.OperatingSystem.
/// </summary>
public class DeviceOs : ILookupEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = [];
}