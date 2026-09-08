namespace DeviceManager.Core.Exceptions;

/// <summary>
/// Custom exception for entiteter der ikke findes.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} med key '{key}' blev ikke fundet.") { }
}