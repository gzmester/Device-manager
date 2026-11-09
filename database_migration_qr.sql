-- ═══════════════════════════════════════════════════════════
-- QR-koder tabel — til scannings-/checkout-flow
-- Kør på gruppens MySQL-server (samme DB som devices)
-- ═══════════════════════════════════════════════════════════

CREATE TABLE IF NOT EXISTS qr_codes (
    id           INT          NOT NULL AUTO_INCREMENT,
    code         VARCHAR(100) NOT NULL,
    item_name    VARCHAR(200) NOT NULL,
    is_available TINYINT(1)   NOT NULL DEFAULT 1,
    created_date DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at   DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_qr_code (code),
    KEY idx_qr_available (is_available)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- (valgfri) seed-data til test
INSERT INTO qr_codes (code, item_name, is_available) VALUES
    ('DM-QR-0001', 'Dell Latitude 5440 — udlån #1', 1),
    ('DM-QR-0002', 'HP EliteBook 840 — udlån #2', 1),
    ('DM-QR-0003', 'MacBook Air M2 — udlån #3', 0)
ON DUPLICATE KEY UPDATE item_name = VALUES(item_name);