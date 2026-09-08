namespace DeviceManager.Core.Enums;

/// <summary>
/// Brugerroller med tilhørende permissions.
/// Admin = fuld adgang, Manager = læs/skriv, Viewer = kun læs.
/// </summary>
public enum RoleType
{
    Admin,
    Manager,
    Viewer
}