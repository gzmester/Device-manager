namespace DeviceManager.Core.Entities;

/// <summary>
/// Hovedtabel for enheder — den normaliserede devices-tabel.
/// Erstattet itreg som primær datakilde: FK'er til categories, operating_systems,
/// it_departments; bruger via device_users; statushistorik via device_status_logs.
/// </summary>
public class Device
{
    public int Id { get; set; }

    // Hardware-identitet
    public string Hostname { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public string? ModelName { get; set; }
    public bool? DeviceActive { get; set; }

    // FK-lookups
    public int? CategoryId { get; set; }
    public int? OsId { get; set; }
    public int? ItDepartmentId { get; set; }

    // Metadata
    public string? Comment { get; set; }
    public DateTime? Registration { get; set; }
    public DateTime? BssDate { get; set; }
    public DateTime? Warranty { get; set; }
    public DateTime? DeviceLogon { get; set; }

    // Timestamps (håndteret af DB)
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Category? Category { get; set; }
    public DeviceOs? Os { get; set; }
    public ItDepartment? ItDepartment { get; set; }
    public ICollection<DeviceUser> DeviceUsers { get; set; } = [];
    public ICollection<DeviceStatusLog> DeviceStatusLogs { get; set; } = [];
}