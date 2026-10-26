using System.Text.Json.Serialization;

namespace DeviceManager.Core.Entities;

/// <summary>
/// Nuværende bruger-tildeling på en enhed (devices ↔ bruger-tilknytning).
/// Én enhed kan have flere historiske tildelinger — seneste assigned_date er aktiv.
/// </summary>
public class DeviceUser
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string Auid { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public DateTime AssignedDate { get; set; }

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public Device Device { get; set; } = null!;
    public Department? Department { get; set; }
}