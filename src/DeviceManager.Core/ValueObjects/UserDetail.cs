using DeviceManager.Core.Entities;

namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// En bruger med alle tilknyttede enheder.
/// </summary>
public class UserDetail
{
    public UserSummary User { get; set; } = new();
    public IEnumerable<Itreg> Devices { get; set; } = [];
}
