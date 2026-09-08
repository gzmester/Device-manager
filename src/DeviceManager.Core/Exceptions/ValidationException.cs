namespace DeviceManager.Core.Exceptions;

/// <summary>
/// Custom exception for valideringsfejl.
/// </summary>
public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("En eller flere valideringsfejl opstod.")
    {
        Errors = errors;
    }
}