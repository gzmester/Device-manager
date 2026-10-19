using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Repository for brugerkonti (login).
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameWithRoleAsync(string username);
    Task<bool> UsernameExistsAsync(string username);
    Task<bool> EmailExistsAsync(string email);
}

/// <summary>
/// Repository for refresh-tokens.
/// </summary>
public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
    Task RevokeAllForUserAsync(int userId);
}