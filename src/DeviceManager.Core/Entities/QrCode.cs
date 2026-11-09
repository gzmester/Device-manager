namespace DeviceManager.Core.Entities;

/// <summary>
/// QR-koder til scanning i appen — knytter en QR-kode til et enhedsnavn.
/// is_available bruges til "checkout"-flow: ledig = 1, udlånt/optaget = 0.
/// </summary>
public class QrCode
{
    public int Id { get; set; }

    /// <summary>Selve QR-indholdet (den unikke kode der scannes)</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Navn på det item QR-koden peger på (fx "Dell Latitude 5440")</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>1 = tilgængelig til udlån, 0 = optaget/udlånt</summary>
    public bool IsAvailable { get; set; } = true;

    // Timestamps (håndteret af DB)
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedAt { get; set; }
}