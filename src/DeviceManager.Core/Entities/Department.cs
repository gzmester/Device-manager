namespace DeviceManager.Core.Entities;

using System.Text.Json.Serialization;

/// <summary>
/// Lookup-tabel for afdelinger (BSS Økonomi, osv.).
/// Bruges af device_users.
/// </summary>
public class Department : ILookupEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public ICollection<DeviceUser> DeviceUsers { get; set; } = [];
}