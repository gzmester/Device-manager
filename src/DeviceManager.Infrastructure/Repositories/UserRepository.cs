using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Repository for brugerkonti (login).
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    // Rollen hentes altid med — /auth/me og brugeradministrationen viser den
    public override async Task<User?> GetByIdAsync(int id)
        => await _dbSet
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

    public override async Task<IEnumerable<User>> GetAllAsync()
        => await _dbSet
            .Include(u => u.Role)
            .OrderBy(u => u.Username)
            .ToListAsync();

    public async Task<User?> GetByUsernameAsync(string username)
        => await _dbSet.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User?> GetByEmailAsync(string email)
        => await _dbSet.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByUsernameWithRoleAsync(string username)
        => await _dbSet
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);

    public async Task<bool> UsernameExistsAsync(string username)
        => await _dbSet.AnyAsync(u => u.Username == username);

    public async Task<bool> EmailExistsAsync(string email)
        => await _dbSet.AnyAsync(u => u.Email == email);
}

/// <summary>
/// Repository for refresh-tokens.
/// </summary>
public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(AppDbContext context) : base(context) { }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
        => await _dbSet
            .Include(t => t.User).ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

    public async Task RevokeAllForUserAsync(int userId)
    {
        var active = await _dbSet
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();

        foreach (var token in active)
            token.RevokedAt = DateTime.UtcNow;

        if (active.Count > 0)
            await _context.SaveChangesAsync();
    }
}