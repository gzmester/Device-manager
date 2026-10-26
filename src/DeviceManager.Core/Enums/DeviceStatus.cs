namespace DeviceManager.Core.Enums;

/// <summary>
/// Enhedsstatus i itreg-tabellen (tbl_status).
/// Navnene skal matche værdierne i databasen præcist.
/// </summary>
public enum DeviceStatus
{
    Aktiv,
    Til_Refurb,
    Afhentet_af_Refurb,
    Userinaktiv,
    Brugt_lager,
    Reservedele,
    Tyveri
}
