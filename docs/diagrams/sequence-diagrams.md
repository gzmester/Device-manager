# Sekvensdiagrammer - Device Manager

## 1: API-nøgle autentifikation og enhedssøgning

```mermaid
sequenceDiagram
    actor Bruger
    participant API as REST API
    participant Auth as Auth Middleware
    participant DB as Database
    participant Intune as MS Graph / Intune
    participant Azure as MS Graph / Azure AD
    participant Log as Audit Log

    Bruger->>API: GET /api/v1/devices?serial=ABC123<br/>Header: Authorization: Bearer tbx_...

    API->>Auth: Valider API-nøgle
    Auth->>DB: SELECT * FROM api_keys<br/>WHERE key_prefix = 'tbx_...' AND is_active = 1
    DB-->>Auth: API-nøgle fundet + role_id
    Auth->>DB: SELECT * FROM roles WHERE id = role_id
    DB-->>Auth: Rolle + permissions (JSON)
    Auth->>DB: UPDATE api_keys SET last_used_at = NOW()<br/>WHERE id = api_key_id

    Auth-->>API: ✅ Autentificeret (role: manager)

    API->>DB: SELECT * FROM itreg WHERE tbl_serialnumber = 'ABC123'
    DB-->>API: itreg-række fundet

    API->>Intune: GET /deviceManagement/managedDevices<br/>?filter=serialNumber eq 'ABC123'
    Intune-->>API: IntuneManagedDevice data

    API->>Azure: GET /devices<br/>?filter=serialNumber eq 'ABC123'
    Azure-->>API: AzureADDevice data

    API->>API: Enrichment: flet itreg + Intune + Azure

    API->>Log: INSERT INTO api_request_log<br/>(api_key_id, method, path, status_code, response_time_ms)
    Log-->>DB: Gemt

    API-->>Bruger: 200 OK<br/>{ enriched device data }
```

## 2: Oprettelse af ny API-nøgle

```mermaid
sequenceDiagram
    actor Admin
    participant API as REST API
    participant Auth as Auth Middleware
    participant KeyService as API Key Service
    participant DB as Database

    Admin->>API: POST /api/v1/api-keys<br/>{ name, role_id, user_auid, expires_at }
    API->>Auth: Valider admin API-nøgle
    Auth->>DB: Tjek at kaldende bruger har role = admin
    DB-->>Auth: ✅ Admin bekræftet

    Auth-->>API: Autoriseret

    API->>KeyService: Opret ny API-nøgle
    KeyService->>KeyService: Generer tbx_... nøgle<br/>SHA-256 hash<br/>Gem prefix (første 12 tegn)
    KeyService->>DB: INSERT INTO api_keys<br/>(name, key_hash, key_prefix, user_auid, role_id, expires_at)
    DB-->>KeyService: ✅ Gemt

    KeyService-->>API: Nøgle oprettet
    API-->>Admin: 201 Created<br/>{ id, name, key: "tbx_... (vises kun én gang!)", role, expires_at }
```

## 3: Intune Sync Workflow

```mermaid
sequenceDiagram
    participant Cron as Scheduled Job / Cron
    participant Sync as Intune Sync Service
    participant TokenCache as Token Cache
    participant MSGraph as MS Graph API
    participant DB as Database (itreg)

    Cron->>Sync: Start sync (f.eks. hver 6. time)

    Sync->>TokenCache: Hent access_token
    alt Token udløbet
        TokenCache->>MSGraph: OAuth2 refresh_token → nyt access_token
        MSGraph-->>TokenCache: Nyt token-par
    end
    TokenCache-->>Sync: access_token

    Sync->>MSGraph: GET /deviceManagement/managedDevices?$top=999
    MSGraph-->>Sync: Liste af IntuneManagedDevice

    loop For hver enhed
        Sync->>DB: SELECT * FROM itreg WHERE tbl_serialnumber = ?
        alt Enhed findes i itreg
            DB-->>Sync: itreg-række
            Sync->>Sync: Sammenlign data<br/>(compliance, OS version, storage, etc.)
            alt Data ændret
                Sync->>DB: UPDATE itreg SET ... WHERE serialnumber = ?
            end
        else Enhed findes ikke
            Sync->>DB: INSERT INTO itreg (tbl_serialnumber, tbl_status, ...)
        end
    end

    Sync-->>Cron: Sync fuldført (opdateret X enheder)
```