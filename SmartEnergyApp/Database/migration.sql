-- Migration script for SmartEnergyApp schema extensions
-- Ensure required tables exist
CREATE TABLE IF NOT EXISTS houses (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    house_name VARCHAR(100) NOT NULL,
    address VARCHAR(200) NOT NULL,
    sqft DECIMAL(10,2) NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS tariff_types (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE,
    rate_per_unit DECIMAL(10,4) NOT NULL,
    description TEXT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS meters (
    id INT AUTO_INCREMENT PRIMARY KEY,
    house_id INT NOT NULL,
    meter_number VARCHAR(50) NOT NULL UNIQUE,
    tariff_type INT NOT NULL,
    connection_date DATE NOT NULL,
    is_active TINYINT(1) DEFAULT 1,
    FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
    FOREIGN KEY (tariff_type) REFERENCES tariff_types(id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS bills (
    id INT AUTO_INCREMENT PRIMARY KEY,
    meter_id INT NOT NULL,
    billing_month DATE NOT NULL,
    units_consumed DECIMAL(10,4) NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    due_date DATE NOT NULL,
    paid_status TINYINT(1) DEFAULT 0,
    FOREIGN KEY (meter_id) REFERENCES meters(id) ON DELETE CASCADE,
    UNIQUE KEY uk_meter_month (meter_id, billing_month)
) ENGINE=InnoDB;

-- Sample data for three users (assuming users table exists)
INSERT INTO users (username, password_hash, email) VALUES
    ('alice', SHA2('alicepwd',256), 'alice@example.com'),
    ('bob', SHA2('bobpwd',256), 'bob@example.com'),
    ('carol', SHA2('carolpwd',256), 'carol@example.com')
    ON DUPLICATE KEY UPDATE username=username;

-- Sample tariff types
INSERT INTO tariff_types (name, rate_per_unit, description) VALUES
    ('residential_peak', 0.25, 'Peak hours residential rate'),
    ('residential_offpeak', 0.12, 'Off‑peak residential rate'),
    ('commercial', 0.30, 'Commercial rate'),
    ('industrial', 0.22, 'Industrial rate'),
    ('EV_tariff', 0.18, 'Electric vehicle charging rate')
    ON DUPLICATE KEY UPDATE name=name;

-- Sample houses
INSERT INTO houses (user_id, house_name, address, sqft) VALUES
    (1, 'Alice Home', '123 Maple St', 1500),
    (2, 'Bob Villa', '456 Oak Ave', 2500),
    (3, 'Carol Condo', '789 Pine Rd', 900);

-- Sample meters linked to houses (using first tariff type for demo)
INSERT INTO meters (house_id, meter_number, tariff_type, connection_date) VALUES
    (1, 'MTR-001', 1, CURDATE()),
    (2, 'MTR-002', 2, CURDATE()),
    (3, 'MTR-003', 5, CURDATE());

-- Sample bills for current month (placeholder values)
INSERT INTO bills (meter_id, billing_month, units_consumed, amount, due_date) VALUES
    (1, DATE_SUB(CURDATE(), INTERVAL DAY(CURDATE())-1 DAY), 350, 87.50, DATE_ADD(CURDATE(), INTERVAL 15 DAY)),
    (2, DATE_SUB(CURDATE(), INTERVAL DAY(CURDATE())-1 DAY), 420, 120.00, DATE_ADD(CURDATE(), INTERVAL 15 DAY)),
    (3, DATE_SUB(CURDATE(), INTERVAL DAY(CURDATE())-1 DAY), 180, 54.00, DATE_ADD(CURDATE(), INTERVAL 15 DAY))
    ON DUPLICATE KEY UPDATE amount=amount;
