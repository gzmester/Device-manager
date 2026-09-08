namespace DeviceManager.Core.Entities;

/// <summary>
/// Hovedtabel for enhedsregistrering (Device Registry).
/// Indeholder alle IT-enheder med hostname, status, kategori, OS, model, etc.
/// </summary>
public class Itreg
{
    public int Id { get; set; }

    // Identitet & hardware
    public string Hostname { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public string? Os { get; set; }

    // Bruger & afdeling
    public string? Auid { get; set; }
    public string? Name { get; set; }
    public string? UserEmail { get; set; }
    public string? Department { get; set; }
    public string? UserActive { get; set; }
    public string? DeviceActive { get; set; }

    // Status & logon
    public string Status { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public string? ItDept { get; set; }
    public string? Modifier { get; set; }
    public string? UserLogon { get; set; }
    public string? DeviceLogon { get; set; }

    // Datoer & garanti
    public DateTime? Registration { get; set; }
    public DateTime? BssDate { get; set; }
    public string? Warranty { get; set; }
}