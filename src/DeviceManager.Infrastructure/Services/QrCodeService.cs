using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IQrCodeService.
/// Forretningslogik: unik-kontrol af kode, validering, availability-flow.
/// </summary>
public class QrCodeService : Core.Interfaces.Services.IQrCodeService
{
    private readonly IQrCodeRepository _qrCodeRepository;

    public QrCodeService(IQrCodeRepository qrCodeRepository)
    {
        _qrCodeRepository = qrCodeRepository;
    }

    public async Task<IEnumerable<QrCode>> GetAllAsync(bool? isAvailable = null)
    {
        var all = await _qrCodeRepository.GetAllAsync();
        return isAvailable.HasValue
            ? all.Where(q => q.IsAvailable == isAvailable.Value)
            : all;
    }

    public async Task<QrCode?> GetByIdAsync(int id)
        => await _qrCodeRepository.GetByIdAsync(id);

    public async Task<QrCode?> GetByCodeAsync(string code)
        => await _qrCodeRepository.GetByCodeAsync(code);

    public async Task<QrCode?> GetByItemNameAsync(string itemName)
        => await _qrCodeRepository.GetByItemNameAsync(itemName);

    public async Task<bool> CheckAvailableAsync(string code)
    {
        var qr = await _qrCodeRepository.GetByCodeAsync(code)
            ?? throw new NotFoundException(nameof(QrCode), code);
        return qr.IsAvailable;
    }

    public async Task<QrCode> CreateAsync(string code, string itemName, bool isAvailable = true)
    {
        var errors = Validate(code, itemName);
        if (await _qrCodeRepository.CodeExistsAsync(code))
            errors["code"] = ["QR-koden findes allerede."];
        if (errors.Count > 0)
            throw new ValidationException(errors);

        var qr = new QrCode
        {
            Code = code.Trim(),
            ItemName = itemName.Trim(),
            IsAvailable = isAvailable
        };
        return await _qrCodeRepository.AddAsync(qr);
    }

    public async Task<QrCode> UpdateAsync(int id, string code, string itemName, bool isAvailable)
    {
        var qr = await _qrCodeRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(QrCode), id);

        var errors = Validate(code, itemName);

        // Unik-kontrol — dog OK at beholde sin egen kode
        var existing = await _qrCodeRepository.GetByCodeAsync(code);
        if (existing is not null && existing.Id != id)
            errors["code"] = ["QR-koden er allerede i brug af en anden post."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        qr.Code = code.Trim();
        qr.ItemName = itemName.Trim();
        qr.IsAvailable = isAvailable;
        await _qrCodeRepository.UpdateAsync(qr);
        return qr;
    }

    public async Task<QrCode> SetAvailabilityAsync(int id, bool isAvailable)
    {
        var qr = await _qrCodeRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(QrCode), id);

        qr.IsAvailable = isAvailable;
        await _qrCodeRepository.UpdateAsync(qr);
        return qr;
    }

    public async Task DeleteAsync(int id)
    {
        var qr = await _qrCodeRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(QrCode), id);
        await _qrCodeRepository.DeleteAsync(id);
    }

    private static Dictionary<string, string[]> Validate(string code, string itemName)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(code) || code.Length > 100)
            errors["code"] = ["Koden skal være 1-100 tegn."];
        if (string.IsNullOrWhiteSpace(itemName) || itemName.Length > 200)
            errors["itemName"] = ["ItemName skal være 1-200 tegn."];
        return errors;
    }
}