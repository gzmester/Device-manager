# ER Diagram - Device Manager

> Genereret fra Mermaid Live Editor

```mermaid
erDiagram
    %% ═══════════════════════════════════════════════════════════
    %% HOVEDTABEL: itreg (Device Registry)
    %% ═══════════════════════════════════════════════════════════
    itreg {
        INT id PK
        VARCHAR tbl_hostname "Hostname / d-nummer"
        VARCHAR tbl_status "Aktiv, Til_Refurb, Afhentet_af_Refurb, Userinaktiv, Brugt_lager, Reservedele, Tyveri"
        VARCHAR tbl_category "PC, Mac, Phone, Tablet, iPad..."
        VARCHAR tbl_os "Windows, macOS, iOS, Android..."
        VARCHAR tbl_modelname "Fx ThinkPad T14s, MacBook Pro"
        VARCHAR tbl_auid "AUID for tildelt bruger"
        VARCHAR tbl_name "Brugernavn"
        VARCHAR tbl_useremail "Bruger-email"
        VARCHAR tbl_department "Afdeling (fx BSS Økonomi)"
        VARCHAR tbl_registration "Registreringsdato"
        VARCHAR tbl_comment "Kommentar"
        VARCHAR tbl_serialnumber "Serienummer"
        VARCHAR tbl_imei "IMEI-nummer (mobil)"
        VARCHAR tbl_itdept "IT-afdeling (fx 1854)"
        VARCHAR tbl_modifier "Sidst ændret af"
        DATE tbl_bssdate "BSS indkøbsdato"
        VARCHAR tbl_warrenty "Garantiudløb"
        VARCHAR tbl_useractive "Er bruger aktiv?"
        VARCHAR tbl_deviceactive "Er enhed aktiv?"
        VARCHAR tbl_userlogon "Sidste bruger-logon"
        VARCHAR tbl_devicelogon "Sidste enhed-logon"
    }

    %% ═══════════════════════════════════════════════════════════
    %% INTUNE MANAGED DEVICE
    %% ═══════════════════════════════════════════════════════════
    IntuneManagedDevice {
        VARCHAR id "Intune device ID"
        VARCHAR deviceName "Enhedens navn i Intune"
        VARCHAR managedDeviceName "Intune managed name"
        VARCHAR model "Fx MacBook Pro, ThinkPad T14s"
        VARCHAR manufacturer "Fx Apple, Lenovo"
        VARCHAR serialNumber "Serienummer (match-nøgle til itreg)"
        VARCHAR operatingSystem "Windows, macOS, iOS, Android"
        VARCHAR osVersion "Fx 14.7.1, 10.0.22631"
        VARCHAR osBuildNumber "OS build-nummer"
        VARCHAR complianceState "Compliant, Noncompliant, Unknown"
        VARCHAR encryptionState "Encrypted, NotEncrypted, Ukendt"
        VARCHAR managedBy "Intune, MDM, ConfigManager"
        VARCHAR managementAgent "Intune, MDM, ConfigManager"
        VARCHAR managementState "Managed, Unmanaged"
        VARCHAR enrollmentType "AzureADJoined, BYOD..."
        BOOLEAN azureADRegistered "Registreret i Azure AD?"
        BOOLEAN isSupervised "Supervised mode (iOS/macOS)"
        VARCHAR jailBroken "Jailbroken/rooted status"
        VARCHAR emailAddress "Brugerens email i Intune"
        DATETIME enrolledDateTime "Hvornår enrolled i Intune"
        DATETIME lastCheckIn "Sidste Intune sync (lastSyncDateTime)"
        VARCHAR assignedUser "userDisplayName / userPrincipalName"
        VARCHAR wifiMac "WiFi MAC-adresse"
        DECIMAL storageGB "Total lagerplads i GB"
        DECIMAL freeStorageGB "Ledig lagerplads i GB"
        VARCHAR architecture "Processor-arkitektur"
    }

    %% ═══════════════════════════════════════════════════════════
    %% AZURE AD DEVICE
    %% ═══════════════════════════════════════════════════════════
    AzureADDevice {
        VARCHAR id "Azure AD device object ID"
        VARCHAR displayName "Enhedens navn i Azure AD"
        VARCHAR operatingSystem "Windows, macOS..."
        VARCHAR operatingSystemVersion "OS version i Azure AD"
        BOOLEAN isCompliant "Compliance i Azure AD"
        BOOLEAN isManaged "MDM-managed i Azure AD"
        VARCHAR trustType "AzureAD, ServerAD, Workplace"
        DATETIME approximateLastSignInDateTime "Sidste login (approximativ)"
        VARCHAR deviceId "Azure AD device ID (GUID)"
        VARCHAR manufacturer "Producent"
        VARCHAR model "Model"
        VARCHAR enrollmentType "Enrollment-metode"
        VARCHAR mdmAppId "MDM app ID"
        DATETIME registrationDateTime "Registreringsdato i Azure AD"
        BOOLEAN isEnrolledInIntune "Er enrolled i Intune?"
    }

    %% ═══════════════════════════════════════════════════════════
    %% INTUNE MODEL LOOKUP
    %% ═══════════════════════════════════════════════════════════
    IntuneModelLookup {
        VARCHAR model "Fx MacBook Pro"
        VARCHAR manufacturer "Fx Apple"
        VARCHAR serialNumber "Serienummer"
    }

    %% ═══════════════════════════════════════════════════════════
    %% ROLLER & API-NØGLER & LOG
    %% ═══════════════════════════════════════════════════════════
    roles {
        INT id PK
        VARCHAR name UK "admin, manager, viewer"
        VARCHAR display_name
        JSON permissions
        TINYINT is_system
        DATETIME created_at
        DATETIME updated_at
    }

    api_keys {
        INT id PK
        VARCHAR name
        VARCHAR key_hash UK "SHA-256 hash"
        VARCHAR key_prefix "Første 12 tegn (tbx_...)"
        VARCHAR user_auid
        INT role_id FK
        JSON permissions "Override af rolle-permissions"
        DATETIME last_used_at
        DATETIME expires_at
        TINYINT is_active
        DATETIME created_at
        DATETIME updated_at
    }

    api_request_log {
        BIGINT id PK
        INT api_key_id FK
        VARCHAR user_auid
        VARCHAR method "GET, POST, PUT, DELETE"
        VARCHAR path
        INT status_code
        VARCHAR ip_address
        VARCHAR user_agent
        INT response_time_ms
        DATETIME created_at
    }

    settings {
        INT id PK
        VARCHAR setting_key UK
        TEXT setting_value
    }

    %% ═══════════════════════════════════════════════════════════
    %% RELATIONER
    %% ═══════════════════════════════════════════════════════════
    itreg ||--o| IntuneManagedDevice : "tbl_serialnumber ↔ serialNumber"
    itreg ||--o| AzureADDevice : "tbl_serialnumber ↔ serialNumber"
    itreg ||--o| IntuneModelLookup : "tbl_serialnumber ↔ serialNumber"
    roles ||--o{ api_keys : "har rolle"
    api_keys ||--o{ api_request_log : "logges"
```