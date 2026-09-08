using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.ExternalClients;

/// <summary>
/// MS Graph API klient — henter data fra Intune og Azure AD.
/// Bruger OAuth2 Client Credentials flow til autentifikation.
/// </summary>
public class MsGraphClient
{
    // TODO: Implementér OAuth2 Client Credentials flow
    // TODO: Implementér token caching med refresh tokens
    // TODO: Implementér retry-policy med Polly
}