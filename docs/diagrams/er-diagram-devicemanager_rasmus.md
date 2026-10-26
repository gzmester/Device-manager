# ER Diagram — Device Manager (devicemanager_rasmus)

> Genereret fra den *modificerede* database `devicemanager_rasmus` (19. okt 2026).
> `devices` er nu **hovedtabel** (normaliseret med FK-lookups). `itreg` er legacy og mappes ikke i EF.

## Rækketal pr. tabel

| Tabel | Rows | Beskrivelse |
|---|---|---|
| `devices` | 4 042 | **Hovedtabel** — hardware-identitet + FK-lookups |
| `device_users` | 4 042 | Bruger-tildelinger (auid + afdeling) pr. device |
| `device_status_logs` | 4 042 | Statushistorik pr. device (status + dato + modifier) |
| `users` | 5 | **NY 19. okt**: Login-brugere (username + PBKDF2-hash + email + role_id) |
| `refresh_tokens` | 16 | **NY 19. okt**: Session-fornyelse (SHA-256-hashed refresh-tokens, rotation) |
| `categories` | 9 | Lookup: computer, Mac, iPhone, iPad... |
| `operating_systems` | 11 | Lookup: Windows, macOS, Android... |
| `departments` | 42 | Lookup: BSS-afdelinger (bruges af device_users) |
| `it_departments` | 4 | Lookup: IT-afdelinger (fx 1854) |
| `statuses` | 7 | Lookup: Aktiv, Til_Refurb, Reservedele, Tyveri... |
| `roles` | 3 | admin, manager, viewer — **fælles for både User og ApiKey** |
| `api_keys` | 2 | API-nøgler (SHA-256 hash + prefix, "tbx_...") |
| `api_request_log` | 20+ | Audit log (method/path/status/tid/IP) |
| `settings` | 5 | Key/value konfiguration |
| `itreg` | 3 945 | ⚠️ **LEGACY** — fladvist skema, udkonkurreret af `devices` |

```mermaid
erDiagram
    %% ═══════════════════════════════════════════════════════════
    %% HOVEDTABEL: devices (Device Registry, normaliseret)
    %% ═══════════════════════════════════════════════════════════
    devices {
        INT id PK
        VARCHAR(100) hostname "UNIQUE + indeks"
        VARCHAR(100) serial_number "indeks — match-nøgle til Intune/AAD"
        VARCHAR(20) imei "Mobil-nummer"
        VARCHAR(200) model_name
        TINYINT device_active "default 0"
        INT category_id FK
        INT os_id FK
        INT it_department_id FK
        VARCHAR(1000) comment
        DATETIME registration
        DATETIME bss_date "BSS indkøbsdato"
        DATETIME warranty "Garantiudløb"
        DATETIME device_logon
        DATETIME created_date "auto"
        DATETIME updated_at "auto-update"
    }

    device_users {
        INT id PK
        INT device_id FK
        VARCHAR(50) auid "AUID for tildelt bruger"
        INT department_id FK
        DATETIME assigned_date "auto — seneste = aktiv tildeling"
    }

    device_status_logs {
        INT id PK
        INT device_id FK
        INT status_id FK
        DATETIME date "auto — seneste = aktuel status"
        VARCHAR(100) modifier "Hvem ændrede"
    }

    %% ═══════════════════════════════════════════════════════════
    %% BRUGER-AUTH (19. okt 2026)
    %% ═══════════════════════════════════════════════════════════
    users {
        INT id PK
        VARCHAR(50) username UK "login-navn"
        VARCHAR(200) password_hash "PBKDF2$100000$salt$hash"
        VARCHAR(200) email UK
        VARCHAR(200) full_name
        INT role_id FK "↔ roles — SAMME rolle-tabel som api_keys"
        TINYINT is_active "default 1"
        DATETIME created_at "auto"
        DATETIME updated_at "auto-update"
    }

    refresh_tokens {
        INT id PK
        INT user_id FK
        VARCHAR(64) token_hash UK "SHA-256 af raw-token"
        DATETIME expires_at "7 dage"
        DATETIME created_at "auto"
        VARCHAR(45) created_by_ip
        VARCHAR(200) replaced_by_token "rotation-chain"
        DATETIME revoked_at "logout / rotation / deactivation"
    }

    %% ═══════════════════════════════════════════════════════════
    %% LOOKUP-TABELLER
    %% ═══════════════════════════════════════════════════════════
    categories {
        INT id PK
        VARCHAR(50) name UK "computer, Mac, iPhone, iPad, Phone..."
    }

    operating_systems {
        INT id PK
        VARCHAR(50) name UK "Windows, macOS, iOS, Android..."
    }

    departments {
        INT id PK
        VARCHAR(100) name UK "BSS-afdelinger (42 stk)"
    }

    it_departments {
        INT id PK
        VARCHAR(100) name UK "IT-afdelinger (fx 1854)"
    }

    statuses {
        INT id PK
        VARCHAR(50) name UK "Aktiv, Til_Refurb, Reservedele, Tyveri..."
    }

    %% ═══════════════════════════════════════════════════════════
    %% ROLLER & API-NØGLER & LOG & SETTINGS
    %% ═══════════════════════════════════════════════════════════
    roles {
        INT id PK
        VARCHAR(50) name UK "admin, manager, viewer"
        VARCHAR(200) description
        TEXT permissions "JSON (nullable i skema, udfyldt i seed)"
    }

    api_keys {
        INT id PK
        VARCHAR(20) key_prefix "Første 8 tegn (tbx_...)"
        VARCHAR(64) key_hash "SHA-256"
        INT role_id FK
        VARCHAR(200) description
        DATETIME created_at "auto"
        DATETIME expires_at
        TINYINT is_active "default 1, nullable"
    }

    api_request_log {
        INT id PK
        INT api_key_id FK "nullable — SET NULL ved sletning"
        VARCHAR(10) method
        VARCHAR(500) path
        INT status_code
        BIGINT response_time_ms
        VARCHAR(45) ip_address
        VARCHAR(500) user_agent
        DATETIME requested_at "auto"
    }

    settings {
        INT id PK
        VARCHAR(100) key UK "fx intune_sync_enabled"
        TEXT value
        VARCHAR(200) description
    }

    %% ═══════════════════════════════════════════════════════════
    %% RELATIONER (samme som DB-FK'er)
    %% ═══════════════════════════════════════════════════════════
    devices ||--o{ device_users : "tildelinger (CASCADE)"
    devices ||--o{ device_status_logs : "statushistorik (CASCADE)"
    categories ||--o{ devices : "SET NULL"
    operating_systems ||--o{ devices : "SET NULL"
    it_departments ||--o{ devices : "SET NULL"
    departments ||--o{ device_users : "SET NULL"
    statuses ||--o{ device_status_logs : "RESTRICT"
    roles ||--o{ api_keys : "RESTRICT"
    roles ||--o{ users : "RESTRICT — rolle-systemet er FÆLLES"
    users ||--o{ refresh_tokens : "CASCADE"
    api_keys ||--o{ api_request_log : "SET NULL"

    %% ═══════════════════════════════════════════════════════════
    %% LEGACY — mappes IKKE i EF Core
    %% ═══════════════════════════════════════════════════════════
    itreg {
        INT id PK
        VARCHAR tbl_hostname "⚠️ legacy — erstattes af devices"
        VARCHAR tbl_serialnumber
        VARCHAR tbl_status
        "..." "26 flade kolonner totalt"
    }
```

## EF-mapping-noter (AppDbContext)

- `devices.updated_at` → `ValueGeneratedOnAddOrUpdate` (DB-håndteret)
- `device_users` / `device_status_logs` → `HasDefaultValueSql("CURRENT_TIMESTAMP")`
- Status-ændringer **overskriver ikke** — der indsættes ny række i `device_status_logs` (`AddStatusLogAsync`)
- `itreg` er bevidst **ikke mappet** i `AppDbContext` — databasen skiftede til `devices` d. 29. sep 2026
- C#-navnet `DeviceOs` bruges i stedet for `OperatingSystem` (kollision med `System.OperatingSystem`)