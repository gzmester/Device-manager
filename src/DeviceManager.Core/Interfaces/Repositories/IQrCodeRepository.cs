using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Repository for QR-koder — CRUD + opslag på selve koden.
/// </summary>
public interface IQrCodeRepository : IRepository<QrCode>
{
    /// <summary>Find QR-kode via selve koden (den scannede værdi)</summary>
    Task<QrCode?> GetByCodeAsync(string code);

    /// <summary>Find QR-kode via enhedsnavn (fuzzy match)</summary>
    Task<QrCode?> GetByItemNameAsync(string itemName);

    /// <summary>Tjek om en QR-kode allerede findes (unik-kontrol ved oprettelse)</summary>
    Task<bool> CodeExistsAsync(string code);
}