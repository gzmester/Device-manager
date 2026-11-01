using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using Microsoft.IdentityModel.Tokens;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IAuthService.
/// - Passwords: PBKDF2 (100k iterationer, 16-byte salt) — format PBKDF2$iter$salt$hash
/// - Access-token: JWT (HS256) med claims: sub, name, email, role — kort udløb
/// - Refresh-token: tilfældig 64-byte token gemt SHA-256-hashet i DB, roteres ved brug
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly string _jwtKey;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _accessTokenMinutes;
    private readonly int _refreshTokenDays;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IRoleRepository roleRepository,
        string jwtKey,
        string jwtIssuer,
        string jwtAudience,
        int accessTokenMinutes = 8,
        int refreshTokenDays = 7)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _roleRepository = roleRepository;
        _jwtKey = jwtKey;
        _jwtIssuer = jwtIssuer;
        _jwtAudience = jwtAudience;
        _accessTokenMinutes = accessTokenMinutes;
        _refreshTokenDays = refreshTokenDays;
    }

    // ═════════════════════════ LOGIN ═════════════════════════
    public async Task<AuthResult> LoginAsync(string username, string password, string? ip)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ValidationException(new Dictionary<string, string[]>
                { ["login"] = ["Brugernavn og password skal udfyldes."] });

        var user = await _userRepository.GetByUsernameWithRoleAsync(username)
            ?? throw new UnauthorizedException("Ugyldigt brugernavn eller password.");

        if (user.IsActive != true)
            throw new UnauthorizedException("Brugerkontoen er deaktiveret.");

        if (!VerifyPassword(password, user.PasswordHash))
            throw new UnauthorizedException("Ugyldigt brugernavn eller password.");

        return await IssueTokensAsync(user, ip);
    }

    // ═════════════════════════ REFRESH ═════════════════════════
    public async Task<AuthResult> RefreshAsync(string refreshToken, string? ip)
    {
        var stored = await _refreshTokenRepository.GetByTokenHashAsync(ComputeSha256(refreshToken))
            ?? throw new UnauthorizedException("Ugyldigt refresh-token.");

        if (!stored.IsActive)
            throw new UnauthorizedException("Refresh-token er udløbet eller fjernet.");

        if (stored.User.IsActive != true)
            throw new UnauthorizedException("Brugerkontoen er deaktiveret.");

        // Rotation: gammelt token markeres revoked
        stored.RevokedAt = DateTime.UtcNow;
        await _refreshTokenRepository.UpdateAsync(stored);

        return await IssueTokensAsync(stored.User, ip);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var stored = await _refreshTokenRepository.GetByTokenHashAsync(ComputeSha256(refreshToken));
        if (stored is { IsActive: true })
        {
            stored.RevokedAt = DateTime.UtcNow;
            await _refreshTokenRepository.UpdateAsync(stored);
        }
    }

    // ═════════════════ USER-ADMINISTRATION (admin) ═══════════
    public async Task<User> CreateUserAsync(string username, string password, string email, string? fullName, int roleId)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            errors["username"] = ["Brugernavn skal være mindst 3 tegn."];
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            errors["email"] = ["Ugyldig email."];
        if (PasswordError(password) is { } passwordError)
            errors["password"] = [passwordError];

        if (await _roleRepository.GetByIdAsync(roleId) is null)
            throw new NotFoundException(nameof(Role), roleId);

        if (await _userRepository.UsernameExistsAsync(username))
            errors["username"] = ["Brugernavnet er allerede i brug."];
        if (await _userRepository.EmailExistsAsync(email))
            errors["email"] = ["Emailen er allerede i brug."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        var user = new User
        {
            Username = username.Trim(),
            PasswordHash = HashPassword(password),
            Email = email.Trim(),
            FullName = fullName,
            RoleId = roleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return await _userRepository.AddAsync(user);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
        => await _userRepository.GetAllAsync();

    public async Task<User?> GetUserByIdAsync(int id)
        => await _userRepository.GetByIdAsync(id);

    public async Task DeactivateUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(User), id);
        user.IsActive = false;
        await _userRepository.UpdateAsync(user);
        await _refreshTokenRepository.RevokeAllForUserAsync(id);  // Log alle sessioner ud
    }

    public async Task ChangeRoleAsync(int userId, int roleId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        _ = await _roleRepository.GetByIdAsync(roleId)
            ?? throw new NotFoundException(nameof(Role), roleId);

        user.RoleId = roleId;
        await _userRepository.UpdateAsync(user);
        await _refreshTokenRepository.RevokeAllForUserAsync(userId);  // Tving re-login med ny rolle
    }

    public async Task ChangePasswordAsync(int userId, string newPassword)
    {
        if (PasswordError(newPassword) is { } passwordError)
            throw new ValidationException(new Dictionary<string, string[]>
                { ["password"] = [passwordError] });

        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        user.PasswordHash = HashPassword(newPassword);
        await _userRepository.UpdateAsync(user);
        await _refreshTokenRepository.RevokeAllForUserAsync(userId);
    }

    // ═════════════════ MIN PROFIL ═════════════════
    public async Task<User> UpdateProfileAsync(int userId, string? fullName, string email)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        email = email?.Trim() ?? string.Empty;
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            errors["email"] = ["Ugyldig email."];
        else if (!string.Equals(email, user.Email, StringComparison.OrdinalIgnoreCase)
                 && await _userRepository.EmailExistsAsync(email))
            errors["email"] = ["Emailen er allerede i brug."];

        if (fullName?.Trim().Length > 200)
            errors["fullName"] = ["Navnet må højst være 200 tegn."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        user.FullName = string.IsNullOrWhiteSpace(fullName) ? null : fullName.Trim();
        user.Email = email;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);
        return user;
    }

    public async Task ChangeOwnPasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(User), userId);

        // 400 (ikke 401), så frontend ikke tror sessionen er udløbet
        if (string.IsNullOrEmpty(currentPassword) || !VerifyPassword(currentPassword, user.PasswordHash))
            throw new ValidationException(new Dictionary<string, string[]>
                { ["currentPassword"] = ["Den nuværende adgangskode er forkert."] });

        if (currentPassword == newPassword)
            throw new ValidationException(new Dictionary<string, string[]>
                { ["newPassword"] = ["Den nye adgangskode skal være forskellig fra den nuværende."] });

        if (PasswordError(newPassword) is { } passwordError)
            throw new ValidationException(new Dictionary<string, string[]>
                { ["newPassword"] = [passwordError] });

        user.PasswordHash = HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);
        await _refreshTokenRepository.RevokeAllForUserAsync(userId);  // Log ud overalt
    }

    /// <summary>Fælles adgangskoderegler — null hvis den er gyldig.</summary>
    private static string? PasswordError(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return "Password skal være mindst 8 tegn.";
        if (!password.Any(char.IsDigit) || !password.Any(char.IsUpper))
            return "Password skal indeholde mindst ét tal og ét stort bogstav.";
        return null;
    }

    // ═════════════════ TOKEN-GENERERING ═════════════════
    private async Task<AuthResult> IssueTokensAsync(User user, string? ip)
    {
        var now = DateTime.UtcNow;
        var accessExpires = now.AddMinutes(_accessTokenMinutes);
        var refreshExpires = now.AddDays(_refreshTokenDays);

        var jwt = GenerateJwt(user, now, accessExpires);
        var rawRefresh = GenerateSecureToken();
        var hashed = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = ComputeSha256(rawRefresh),
            ExpiresAt = refreshExpires,
            CreatedAt = now,
            CreatedByIp = ip
        };
        await _refreshTokenRepository.AddAsync(hashed);

        return new AuthResult(jwt, accessExpires, rawRefresh, refreshExpires, user);
    }

    private string GenerateJwt(User user, DateTime issuedAt, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Name, user.Username),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("role", user.Role?.Name ?? "viewer"),
            new("role_id", user.RoleId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (!string.IsNullOrEmpty(user.FullName))
            claims.Add(new Claim("full_name", user.FullName));

        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            notBefore: issuedAt,
            expires: expiresAt,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateSecureToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    // ═════════════════ PASSWORD-HASHING (PBKDF2) ═════════════════
    public static string HashPassword(string password, int iterations = 100_000)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
        return $"PBKDF2${iterations}${Convert.ToHexString(salt)}${Convert.ToHexString(hash)}";
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        // Format: PBKDF2$100000$SALTHEX$HASHHEX (case-insensitive hex)
        var parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2") return false;

        var iterations = int.Parse(parts[1]);
        var salt = Convert.FromHexString(parts[2]);
        var expected = Convert.FromHexString(parts[3]);

        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static string ComputeSha256(string input)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
}