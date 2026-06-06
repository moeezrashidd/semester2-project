DROP DATABASE IF EXISTS smartenergy;
CREATE DATABASE smartenergy;
USE smartenergy;

CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_username (username),
    INDEX idx_email (email)
);

CREATE TABLE tariff_slabs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    slab_name VARCHAR(50) NOT NULL,
    min_units DECIMAL(10,2) NOT NULL,
    max_units DECIMAL(10,2) NULL,
    rate_per_unit DECIMAL(10,2) NOT NULL,
    CONSTRAINT chk_units CHECK (max_units IS NULL OR max_units > min_units)
);

CREATE TABLE appliances (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    name VARCHAR(100) NOT NULL,
    type VARCHAR(50) NOT NULL,
    power_rating_watts DECIMAL(10,2) NOT NULL,
    is_active TINYINT DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT chk_power_rating CHECK (power_rating_watts > 0),
    INDEX idx_user_id (user_id)
);

CREATE TABLE usage_logs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    appliance_id INT NOT NULL,
    user_id INT NOT NULL,
    start_time DATETIME NOT NULL,
    end_time DATETIME NOT NULL,
    duration_minutes DECIMAL(10,2) NOT NULL,
    energy_consumed_kwh DECIMAL(10,4) NOT NULL,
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

CREATE TABLE monthly_summary (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    billing_month DATE NOT NULL,
    total_energy_kwh DECIMAL(10,2) NOT NULL DEFAULT 0,
    estimated_cost DECIMAL(10,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    UNIQUE KEY uq_user_month (user_id, billing_month),
    INDEX idx_summary_month (billing_month)
);

CREATE TABLE deleted_logs_history (
    id INT AUTO_INCREMENT PRIMARY KEY,
    log_id INT NOT NULL,
    appliance_id INT NOT NULL,
    user_id INT NOT NULL,
    deleted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    reason VARCHAR(255) NULL,
    INDEX idx_deleted_user_id (user_id),
    INDEX idx_deleted_appliance_id (appliance_id)
);

CREATE TABLE predictions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    predicted_bill DECIMAL(10,2) NOT NULL,
    predicted_units DECIMAL(10,2) NOT NULL,
    month DATE NOT NULL,
    confidence DECIMAL(5,2) DEFAULT 85.00,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    INDEX idx_pred_user_month (user_id, month)
);

CREATE TABLE recommendations (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    recommendation_text TEXT NOT NULL,
    savings_estimate DECIMAL(10,2),
    recommendation_date DATE NOT NULL,
    is_implemented TINYINT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    INDEX idx_rec_user_date (user_id, recommendation_date)
);

DELIMITER //

DROP TRIGGER IF EXISTS before_usage_insert//
CREATE TRIGGER before_usage_insert
BEFORE INSERT ON usage_logs
FOR EACH ROW
BEGIN
    IF NEW.duration_minutes < 0 OR NEW.duration_minutes > 1440 THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'Duration must be between 0 and 24 hours (1440 minutes).';
    END IF;
END//

DROP TRIGGER IF EXISTS after_usage_insert//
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
END//

DROP TRIGGER IF EXISTS after_usage_delete//
CREATE TRIGGER after_usage_delete
AFTER DELETE ON usage_logs
FOR EACH ROW
BEGIN
    INSERT INTO deleted_logs_history (log_id, appliance_id, user_id, deleted_at, reason)
    VALUES (OLD.id, OLD.appliance_id, OLD.user_id, NOW(), 'Deleted via trigger');
END//

DELIMITER ;

INSERT INTO tariff_slabs (slab_name, min_units, max_units, rate_per_unit) VALUES
('Lifeline', 0, 50, 3.95),
('Low Usage', 51, 100, 7.74),
('Moderate Usage', 101, 200, 10.06),
('High Usage', 201, NULL, 14.63);

INSERT INTO users (username, password_hash, email) VALUES
('testuser', 'testuser', 'testuser@example.com'),
('john_doe', 'pbkdf2:sha256:260000$johnhash2', 'john.doe@email.com'),
('jane_smith', 'pbkdf2:sha256:260000$janehash3', 'jane.smith@email.com'),
('bob_wilson', 'pbkdf2:sha256:260000$bobhash4', 'bob.wilson@email.com'),
('alice_brown', 'pbkdf2:sha256:260000$alicehash5', 'alice.brown@email.com'),
('raj_patel', 'pbkdf2:sha256:260000$rajhash6', 'raj.patel@email.com');

INSERT INTO appliances (user_id, name, type, power_rating_watts) VALUES
(1, 'Living Room AC', 'Air Conditioner', 1500.00),
(1, 'Kitchen Refrigerator', 'Refrigerator', 400.00),
(1, 'Master Bedroom Heater', 'Heater', 2000.00),
(1, 'LED TV 55 Inch', 'Television', 120.00),
(1, 'Washing Machine', 'Washer', 800.00),
(2, 'Living Room AC', 'Air Conditioner', 1800.00),
(2, 'Kitchen Refrigerator', 'Refrigerator', 450.00),
(2, 'TV Samsung 65 Inch', 'Television', 150.00),
(2, 'Water Heater', 'Heater', 2500.00),
(2, 'Microwave Oven', 'Kitchen Appliance', 1200.00),
(2, 'Ceiling Fan', 'Fan', 75.00),
(3, 'Split AC', 'Air Conditioner', 1200.00),
(3, 'Mini Refrigerator', 'Refrigerator', 250.00),
(3, 'Laptop and Monitor', 'Electronics', 200.00),
(3, 'Air Fryer', 'Kitchen Appliance', 1400.00),
(3, 'LED Lights 5 Units', 'Lighting', 50.00),
(4, 'Central AC', 'Air Conditioner', 3500.00),
(4, 'Double Door Fridge', 'Refrigerator', 600.00),
(4, 'Home Theater', 'Television', 400.00),
(4, 'Pool Pump', 'Other', 1500.00),
(4, 'Electric Oven', 'Kitchen Appliance', 3000.00),
(4, 'Water Purifier', 'Other', 100.00),
(5, 'Desk Fan', 'Fan', 50.00),
(5, 'Small Refrigerator', 'Refrigerator', 300.00),
(5, 'LED TV 40 Inch', 'Television', 80.00),
(5, 'Rice Cooker', 'Kitchen Appliance', 600.00),
(5, 'Table Lamp', 'Lighting', 40.00),
(6, 'Window AC', 'Air Conditioner', 1400.00),
(6, 'Refrigerator', 'Refrigerator', 350.00),
(6, 'Ceiling Fans 3 Units', 'Fan', 200.00),
(6, 'Computer Setup', 'Electronics', 300.00),
(6, 'Geyser', 'Heater', 2000.00);

INSERT INTO usage_logs (appliance_id, user_id, start_time, end_time, duration_minutes, energy_consumed_kwh) VALUES
(1, 1, '2026-05-01 10:00:00', '2026-05-01 18:00:00', 480.00, 12.00),
(2, 1, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 9.59),
(3, 1, '2026-05-01 06:00:00', '2026-05-01 07:30:00', 90.00, 3.00),
(4, 1, '2026-05-01 20:00:00', '2026-05-01 23:00:00', 180.00, 0.36),
(5, 1, '2026-05-02 09:00:00', '2026-05-02 10:30:00', 90.00, 1.20),
(6, 2, '2026-05-01 09:00:00', '2026-05-01 17:00:00', 480.00, 14.40),
(7, 2, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 10.79),
(8, 2, '2026-05-01 19:00:00', '2026-05-01 22:00:00', 180.00, 0.45),
(9, 2, '2026-05-01 06:30:00', '2026-05-01 07:00:00', 30.00, 1.25),
(10, 2, '2026-05-01 12:30:00', '2026-05-01 12:35:00', 5.00, 0.10),
(11, 2, '2026-05-01 15:00:00', '2026-05-01 22:00:00', 420.00, 0.53),
(12, 3, '2026-05-01 14:00:00', '2026-05-01 22:00:00', 480.00, 9.60),
(13, 3, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 6.00),
(14, 3, '2026-05-01 10:00:00', '2026-05-01 18:00:00', 480.00, 1.60),
(15, 3, '2026-05-01 19:30:00', '2026-05-01 19:45:00', 15.00, 0.35),
(16, 3, '2026-05-01 19:00:00', '2026-05-01 23:00:00', 240.00, 0.20),
(17, 4, '2026-05-01 08:00:00', '2026-05-01 20:00:00', 720.00, 42.00),
(18, 4, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 14.39),
(19, 4, '2026-05-01 18:00:00', '2026-05-01 22:00:00', 240.00, 1.60),
(20, 4, '2026-05-01 10:00:00', '2026-05-01 14:00:00', 240.00, 6.00),
(21, 4, '2026-05-01 13:00:00', '2026-05-01 14:00:00', 60.00, 3.00),
(22, 4, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 2.40),
(23, 5, '2026-05-01 12:00:00', '2026-05-01 20:00:00', 480.00, 0.40),
(24, 5, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 7.20),
(25, 5, '2026-05-01 19:00:00', '2026-05-01 22:00:00', 180.00, 0.24),
(26, 5, '2026-05-01 08:00:00', '2026-05-01 08:30:00', 30.00, 0.30),
(27, 5, '2026-05-01 19:00:00', '2026-05-01 23:00:00', 240.00, 0.16),
(28, 6, '2026-05-01 11:00:00', '2026-05-01 17:00:00', 360.00, 8.40),
(29, 6, '2026-05-01 00:00:00', '2026-05-01 23:59:00', 1439.00, 8.39),
(30, 6, '2026-05-01 07:00:00', '2026-05-01 23:00:00', 960.00, 3.20),
(31, 6, '2026-05-01 09:00:00', '2026-05-01 17:00:00', 480.00, 2.40),
(32, 6, '2026-05-01 06:30:00', '2026-05-01 07:00:00', 30.00, 1.00);

INSERT INTO predictions (user_id, predicted_bill, predicted_units, month, confidence) VALUES
(1, 285.50, 26.15, '2026-06-01', 87.50),
(2, 298.75, 27.52, '2026-06-01', 86.20),
(3, 195.30, 17.75, '2026-06-01', 89.00),
(4, 725.00, 69.39, '2026-06-01', 91.50),
(5, 92.50, 8.30, '2026-06-01', 94.00),
(6, 258.40, 23.39, '2026-06-01', 88.75);

INSERT INTO recommendations (user_id, recommendation_text, savings_estimate, recommendation_date, is_implemented) VALUES
(1, 'Run AC during off-peak hours (10 PM - 6 AM) to save up to 30 percent on cooling costs', 45.50, '2026-05-15', 0),
(1, 'Replace old refrigerator with 5-star rated model', 35.00, '2026-05-15', 0),
(2, 'Reduce water heater usage from 30 to 15 minutes daily', 22.50, '2026-05-15', 0),
(2, 'Switch to LED lights throughout the house', 18.00, '2026-05-15', 0),
(3, 'Unplug laptop and monitor when not in use', 8.50, '2026-05-15', 1),
(3, 'Use air fryer instead of microwave for small meals', 5.20, '2026-05-15', 0),
(4, 'Schedule pool pump to run only 4 hours during off-peak times', 65.00, '2026-05-15', 0),
(4, 'Clean AC filters monthly to improve efficiency by 15 percent', 42.00, '2026-05-15', 0),
(5, 'Replace desk fan with ceiling fan for better air circulation', 12.00, '2026-05-15', 0),
(5, 'Turn off TV when not watching instead of standby mode', 4.50, '2026-05-15', 1),
(6, 'Set AC temperature to 24 degrees Celsius instead of 20', 28.00, '2026-05-15', 0),
(6, 'Use computer power saving mode when idle', 6.80, '2026-05-15', 0);