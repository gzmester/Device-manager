namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// Flad, læsevenlig udgave af én enhed til AI-søgningen.
/// Indeholder bevidst ingen AUID'er — kun data der må sendes til en AI-model.
/// </summary>
public class DeviceFact
{
    public int Id { get; set; }
    public string Hostname { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public string? Category { get; set; }
    public string? Os { get; set; }
    public string? ItDepartment { get; set; }
    public string? Department { get; set; }      // Nuværende ejers afdeling
    public string? Status { get; set; }          // Seneste status i statusloggen
    public bool HasOwner { get; set; }
    public DateTime? BssDate { get; set; }       // Modtaget dato
    public DateTime? Registration { get; set; }
    public DateTime? Warranty { get; set; }
    public DateTime? DeviceLogon { get; set; }
}
