# Udviklingsplan – Device Manager

## 1. Backend-udvikling

### 1.1 Database-opsætning og tabeller
Implementering af MySQL/MariaDB-databasen med følgende tabeller baseret på ER-diagrammet:

- **itreg** – Hovedtabel for enhedsregistrering (hostname, status, kategori, OS, model, AUID, brugerinfo, afdeling, serienummer, IMEI, garanti, etc.)
- **roles** – Brugerroller med permissions (admin, manager, viewer)
- **api_keys** – API-nøgler med SHA-256 hashing, rolle-binding og udløb
- **api_request_log** – Audit log for alle API-kald (method, path, status code, response time, IP)
- **settings** – Systemkonfiguration (key/value)

**Opgaver:**
- [ ] Opret database-migration scripts (EF Core migrations)
- [ ] Definér entiteter med korrekte datatyper, constraints og relationer
- [ ] Opsæt foreign keys (api_keys.role_id → roles.id, api_request_log.api_key_id → api_keys.id)
- [ ] Tilføj indexes til hyppigt søgte felter (tbl_serialnumber, tbl_hostname, tbl_auid, key_prefix)
- [ ] Seed data for roller (admin, manager, viewer) og default settings

### 1.2 API i C# Clean Architecture
Opsætning af REST API med Clean Architecture-princippet:

**Lagstruktur:**
```
DeviceManager.API          → Controllers, Middleware, DTOs
DeviceManager.Application  → Services, Interfaces, Validators
DeviceManager.Domain        → Entities, Value Objects, Enums
DeviceManager.Infrastructure→ Repositories, DbContext, External API clients
```

**Opgaver:**
- [ ] Opsæt solution med 4 Clean Architecture-projekter
- [ ] Implementér Entity Framework Core med MySQL (Pomelo provider)
- [ ] Opbyg DbContext med DbSets og relationer
- [ ] Implementér Repository-pattern med generisk repository + specifik repositories
- [ ] Byg Auth Middleware (API-nøgle validering via SHA-256 hash + prefix lookup)
- [ ] Byg Role-based Authorization (admin, manager, viewer permissions)
- [ ] Implementér Audit Middleware (log alle requests til api_request_log)
- [ ] Opsæt Rate Limiting middleware (per API-nøgle)
- [ ] Byg CRUD endpoints for itreg (GET, POST, PUT, PATCH, DELETE)
- [ ] Byg enrichment-endpoints (itreg + Intune + Azure AD data samlet)
- [ ] Byg endpoints for API-nøgle administration (kun admin)
- [ ] Byg settings endpoints (CRUD for konfiguration)
- [ ] Implementér MS Graph API klient (OAuth2 Client Credentials flow)
- [ ] Byg Intune sync service (hent managed devices per serienummer)
- [ ] Byg Azure AD sync service (hent device registrations per serienummer)
- [ ] Tilføj error handling med standardiseret fejlformat
- [ ] Skriv unit tests og integration tests

---

## 2. Mobilapplikationsudvikling

### 2.1 Mobilapp til enhedsscanning og -håndtering
Udvikling af en mobilapplikation (Flutter / .NET MAUI) der giver IT-support hurtig adgang til enhedsdata i felten:

**Kernefunktioner:**
- **Barcode/QR-scanning** – Scan serienummer eller hostname direkte fra enheden
- **Enhedssøgning** – Søg på hostname, serienummer, AUID eller brugernavn
- **Enhedsoversigt** – Vis komplet enhedsprofil (itreg + Intune + Azure AD data)
- **Status-opdatering** – Ændr enhedsstatus (Aktiv, Til_Refurb, Afhentet_af_Refurb, Userinaktiv, Brugt_lager, Reservedele, Tyveri)
- **Kommentar-tilføjelse** – Tilføj kommentarer direkte fra mobil
- **Offline-support** – Cache seneste søgninger lokalt

**Opgaver:**
- [ ] Vælg framework (Flutter eller .NET MAUI)
- [ ] Opsæt projektstruktur med Clean Architecture
- [ ] Design UI/UX med fokus på hurtig enhedsopslag
- [ ] Implementér barcode/QR-scanner (Camera + ZXing / ML Kit)
- [ ] Byg REST API-klient med API-nøgle authentication
- [ ] Implementér enhedssøgning med auto-complete
- [ ] Byg detaljeside med enriched device data
- [ ] Implementér status-opdatering (PATCH /api/v1/devices/{id}/status)
- [ ] Tilføj kommentar-funktionalitet
- [ ] Implementér offline cache (SQLite / Hive)
- [ ] Tilføj biometrisk login (fingeraftryk / Face ID) for API-nøgle storage
- [ ] Byg notifikationer for enhedskommentarer eller statusændringer
- [ ] Test på iOS og Android