-- SmartEnergyApp Database Schema for MySQL 8.0

CREATE DATABASE IF NOT EXISTS smartenergy;
USE smartenergy;

-- 1. users
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_username (username),
    INDEX idx_email (email)
);

-- 2. tariff_slabs
CREATE TABLE IF NOT EXISTS tariff_slabs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    slab_name VARCHAR(50) NOT NULL,
    min_units DECIMAL(10, 2) NOT NULL,
    max_units DECIMAL(10, 2) NULL, -- NULL indicates infinity (no upper limit)
    rate_per_unit DECIMAL(10, 2) NOT NULL,
    CONSTRAINT chk_units CHECK (max_units IS NULL OR max_units > min_units)
);

-- 3. appliances
CREATE TABLE IF NOT EXISTS appliances (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    name VARCHAR(100) NOT NULL,
    type VARCHAR(50) NOT NULL,
    power_rating_watts DECIMAL(10, 2) NOT NULL,
    is_active TINYINT(1) DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT chk_power_rating CHECK (power_rating_watts > 0),
    INDEX idx_user_id (user_id)
);

-- 4. usage_logs
CREATE TABLE IF NOT EXISTS usage_logs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    appliance_id INT NOT NULL,
    user_id INT NOT NULL,
    start_time DATETIME NOT NULL,
    end_time DATETIME NOT NULL,
    duration_minutes DECIMAL(10, 2) NOT NULL,
    energy_consumed_kwh DECIMAL(10, 4) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (appliance_id) REFERENCES appliances(id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT chk_times CHECK (end_time > start_time),
    CONSTRAINT chk_energy CHECK (energy_consumed_kwh >= 0),
    UNIQUE KEY uq_appliance_time (appliance_id, start_time),
    INDEX idx_log_user_id (user_id),
    INDEX idx_log_appliance_id (appliance_id),
    INDEX idx_log_start_time (start_time)
);

-- 5. monthly_summary
CREATE TABLE IF NOT EXISTS monthly_summary (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    billing_month DATE NOT NULL, -- Format: YYYY-MM-01
    total_energy_kwh DECIMAL(10, 2) NOT NULL DEFAULT 0,
    estimated_cost DECIMAL(10, 2) NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    UNIQUE KEY uq_user_month (user_id, billing_month),
    INDEX idx_summary_month (billing_month)
);

-- 6. deleted_logs_history
CREATE TABLE IF NOT EXISTS deleted_logs_history (
    id INT AUTO_INCREMENT PRIMARY KEY,
    log_id INT NOT NULL,
    appliance_id INT NOT NULL,
    user_id INT NOT NULL,
    deleted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    reason VARCHAR(255) NULL,
    INDEX idx_deleted_user_id (user_id),
    INDEX idx_deleted_appliance_id (appliance_id)
);

-- 7. Triggers

DELIMITER //

-- before_usage_insert: validates hours between 0-24 (duration_minutes between 0 and 1440)
CREATE TRIGGER before_usage_insert
BEFORE INSERT ON usage_logs
FOR EACH ROW
BEGIN
    IF NEW.duration_minutes < 0 OR NEW.duration_minutes > 1440 THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'Duration must be between 0 and 24 hours (1440 minutes).';
    END IF;
END //

-- after_usage_insert: automatically updates/inserts monthly_summary
CREATE TRIGGER after_usage_insert
AFTER INSERT ON usage_logs
FOR EACH ROW
BEGIN
    DECLARE v_billing_month DATE;
    SET v_billing_month = DATE_FORMAT(NEW.start_time, '%Y-%m-01');

    INSERT INTO monthly_summary (user_id, billing_month, total_energy_kwh, estimated_cost)
    VALUES (NEW.user_id, v_billing_month, NEW.energy_consumed_kwh, 0)
    ON DUPLICATE KEY UPDATE 
        total_energy_kwh = total_energy_kwh + NEW.energy_consumed_kwh;
END //

-- after_usage_delete: archives deleted rows into deleted_logs_history
CREATE TRIGGER after_usage_delete
AFTER DELETE ON usage_logs
FOR EACH ROW
BEGIN
    INSERT INTO deleted_logs_history (log_id, appliance_id, user_id, deleted_at, reason)
    VALUES (OLD.id, OLD.appliance_id, OLD.user_id, NOW(), 'Deleted via trigger');
END //

DELIMITER ;

-- 8. Seed Data

-- Insert 4 Tariff Slabs
INSERT INTO tariff_slabs (slab_name, min_units, max_units, rate_per_unit) VALUES
('Lifeline', 0, 50, 3.95),
('Low Usage', 51, 100, 7.74),
('Moderate Usage', 101, 200, 10.06),
('High Usage', 201, NULL, 14.63);

-- Insert 1 Test User (Assuming password_hash would normally be hashed)
INSERT INTO users (username, password_hash, email) VALUES
('testuser', 'hashed_password_placeholder', 'testuser@example.com');

-- Insert 5 Appliances linked to the test user (user_id = 1)
INSERT INTO appliances (user_id, name, type, power_rating_watts) VALUES
(1, 'Living Room AC', 'Air Conditioner', 1500.00),
(1, 'Kitchen Refrigerator', 'Refrigerator', 400.00),
(1, 'Master Bedroom Heater', 'Heater', 2000.00),
(1, 'LED TV 55 Inch', 'Television', 120.00),
(1, 'Washing Machine', 'Washer', 800.00);


select * from users
