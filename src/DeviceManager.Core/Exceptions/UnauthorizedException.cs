namespace DeviceManager.Core.Exceptions;

/// <summary>
/// Custom exception for uautoriseret adgang.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Adgang nægtet.")
        : base(message) { }
}