using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Resultat af login/refresh — indeholder tokens + brugerinfo til frontend.
/// </summary>
public record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    User User);

/// <summary>
/// Service for bruger-autentifikation: login, refresh, bruger-administration.
/// Udsteder JWT (access) + refresh-token; passwords hashes med PBKDF2.
/// </summary>
public interface IAuthService
{
    /// <summary>Valider login og udsted tokens. Kaster UnauthorizedException ved fejl.</summary>
    Task<AuthResult> LoginAsync(string username, string password, string? ip);

    /// <summary>Byt gyldig refresh-token til nyt token-par. Kaster UnauthorizedException ved fejl.</summary>
    Task<AuthResult> RefreshAsync(string refreshToken, string? ip);

    /// <summary>Invalider refresh-token (logout).</summary>
    Task LogoutAsync(string refreshToken);

    /// <summary>Admin: opret ny bruger. Kaster ValidationException/NotFoundException.</summary>
    Task<User> CreateUserAsync(string username, string password, string email, string? fullName, int roleId);

    /// <summary>Admin: alle brugere.</summary>
    Task<IEnumerable<User>> GetAllUsersAsync();

    /// <summary>Admin: hent bruger.</summary>
    Task<User?> GetUserByIdAsync(int id);

    /// <summary>Admin: deaktivér bruger (kan ikke logge ind).</summary>
    Task DeactivateUserAsync(int id);

    /// <summary>Admin: skift brugerens rolle.</summary>
    Task ChangeRoleAsync(int userId, int roleId);

    /// <summary>Admin eller selv: skift password.</summary>
    Task ChangePasswordAsync(int userId, string newPassword);

    // Min profil — den indloggede bruger retter sig selv
    Task<User> UpdateProfileAsync(int userId, string? fullName, string email);
    Task ChangeOwnPasswordAsync(int userId, string currentPassword, string newPassword);
}