using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Repository for QR-koder.
/// </summary>
public class QrCodeRepository : Repository<QrCode>, IQrCodeRepository
{
    public QrCodeRepository(AppDbContext context) : base(context) { }

    public async Task<QrCode?> GetByCodeAsync(string code)
        => await _dbSet.FirstOrDefaultAsync(q => q.Code == code);

    public async Task<QrCode?> GetByItemNameAsync(string itemName)
        => await _dbSet.FirstOrDefaultAsync(q => q.ItemName == itemName);

    public async Task<bool> CodeExistsAsync(string code)
        => await _dbSet.AnyAsync(q => q.Code == code);
}