using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for QR-koder — fuld CRUD + availability-tjek til scanning.
/// </summary>
public interface IQrCodeService
{
    /// <summary>Hent alle QR-koder (med valgfrit filter på availability)</summary>
    Task<IEnumerable<QrCode>> GetAllAsync(bool? isAvailable = null);

    /// <summary>Hent QR-kode via ID</summary>
    Task<QrCode?> GetByIdAsync(int id);

    /// <summary>Hent QR-kode via selve koden (bruges efter scanning)</summary>
    Task<QrCode?> GetByCodeAsync(string code);

    /// <summary>Hent QR-kode via enhedsnavn</summary>
    Task<QrCode?> GetByItemNameAsync(string itemName);

    /// <summary>Tjek om en QR-kode er tilgængelig — kaster NotFound hvis koden ikke findes</summary>
    Task<bool> CheckAvailableAsync(string code);

    /// <summary>Opret ny QR-kode — validerer at koden er unik</summary>
    Task<QrCode> CreateAsync(string code, string itemName, bool isAvailable = true);

    /// <summary>Opdater eksisterende QR-kode</summary>
    Task<QrCode> UpdateAsync(int id, string code, string itemName, bool isAvailable);

    /// <summary>Sæt availability (checkout/checkin-flow) uden at ændre kode/navn</summary>
    Task<QrCode> SetAvailabilityAsync(int id, bool isAvailable);

    /// <summary>Slet QR-kode</summary>
    Task DeleteAsync(int id);
}