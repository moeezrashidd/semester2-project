-- Smart Energy Consumption and Bill Estimation System Database
-- MySQL 8.0+

DROP DATABASE IF EXISTS smart_energy_db;
CREATE DATABASE smart_energy_db;
USE smart_energy_db;

-- Users Table
CREATE TABLE users (
    user_id INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    email VARCHAR(100) NOT NULL,
    full_name VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Tariff Slabs Table
CREATE TABLE tariff_slabs (
    slab_id INT PRIMARY KEY AUTO_INCREMENT,
    lower_limit INT NOT NULL,
    upper_limit INT,
    base_rate DECIMAL(10, 2) NOT NULL,
    additional_rate DECIMAL(10, 2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Appliances Table
CREATE TABLE appliances (
    appliance_id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    appliance_name VARCHAR(100) NOT NULL,
    wattage INT NOT NULL,
    is_active TINYINT DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    INDEX idx_user_active (user_id, is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Usage Logs Table
CREATE TABLE usage_logs (
    log_id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    appliance_id INT NOT NULL,
    usage_date DATE NOT NULL,
    hours_used DECIMAL(5, 2) NOT NULL,
    units_consumed DECIMAL(10, 2) NOT NULL,
    estimated_bill DECIMAL(10, 2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY unique_usage (user_id, appliance_id, usage_date),
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    FOREIGN KEY (appliance_id) REFERENCES appliances(appliance_id) ON DELETE CASCADE,
    INDEX idx_user_date (user_id, usage_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Monthly Summary Table
CREATE TABLE monthly_summary (
    summary_id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    year INT NOT NULL,
    month INT NOT NULL,
    total_units DECIMAL(10, 2) DEFAULT 0,
    estimated_bill DECIMAL(10, 2) DEFAULT 0,
    last_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE KEY unique_monthly (user_id, year, month),
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    INDEX idx_user_month (user_id, year, month)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Deleted Logs History Table
CREATE TABLE deleted_logs_history (
    history_id INT PRIMARY KEY AUTO_INCREMENT,
    log_id INT NOT NULL,
    user_id INT NOT NULL,
    appliance_id INT NOT NULL,
    usage_date DATE NOT NULL,
    hours_used DECIMAL(5, 2) NOT NULL,
    units_consumed DECIMAL(10, 2) NOT NULL,
    deleted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    INDEX idx_deleted_user (user_id, deleted_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- TRIGGERS

-- Trigger 1: Validate hours_used (0-24) before insert
DELIMITER //
CREATE TRIGGER before_usage_insert
BEFORE INSERT ON usage_logs
FOR EACH ROW
BEGIN
    IF NEW.hours_used < 0 OR NEW.hours_used > 24 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hours used must be between 0 and 24';
    END IF;
END//
DELIMITER ;

-- Trigger 2: Calculate units and update monthly_summary after insert
DELIMITER //
CREATE TRIGGER after_usage_insert
AFTER INSERT ON usage_logs
FOR EACH ROW
BEGIN
    DECLARE slab_id INT;
    DECLARE base_rate DECIMAL(10, 2);
    DECLARE additional_rate DECIMAL(10, 2);
    DECLARE lower_limit INT;
    DECLARE upper_limit INT;
    DECLARE bill DECIMAL(10, 2);
    DECLARE total_units DECIMAL(10, 2);
    DECLARE prev_total DECIMAL(10, 2);
    DECLARE current_month INT;
    DECLARE current_year INT;
    
    SET current_year = YEAR(NEW.usage_date);
    SET current_month = MONTH(NEW.usage_date);
    
    -- Get current month total
    SELECT COALESCE(SUM(units_consumed), 0)
    INTO prev_total
    FROM usage_logs
    WHERE user_id = NEW.user_id
    AND YEAR(usage_date) = current_year
    AND MONTH(usage_date) = current_month
    AND log_id != NEW.log_id;
    
    SET total_units = prev_total + NEW.units_consumed;
    
    -- Calculate bill based on tariff slabs
    SELECT slab_id, base_rate, additional_rate, lower_limit, upper_limit
    INTO slab_id, base_rate, additional_rate, lower_limit, upper_limit
    FROM tariff_slabs
    WHERE lower_limit <= total_units
    AND (upper_limit IS NULL OR total_units <= upper_limit)
    LIMIT 1;
    
    IF slab_id IS NOT NULL THEN
        IF upper_limit IS NULL THEN
            SET bill = base_rate + ((total_units - lower_limit) * additional_rate);
        ELSE
            SET bill = base_rate + ((total_units - lower_limit) * additional_rate);
        END IF;
    ELSE
        SET bill = 0;
    END IF;
    
    UPDATE usage_logs SET estimated_bill = bill WHERE log_id = NEW.log_id;
    
    -- Upsert monthly_summary
    INSERT INTO monthly_summary (user_id, year, month, total_units, estimated_bill)
    VALUES (NEW.user_id, current_year, current_month, total_units, bill)
    ON DUPLICATE KEY UPDATE
        total_units = VALUES(total_units),
        estimated_bill = VALUES(estimated_bill),
        last_updated = CURRENT_TIMESTAMP;
END//
DELIMITER ;

-- Trigger 3: Archive deleted logs to history table
DELIMITER //
CREATE TRIGGER after_usage_delete
AFTER DELETE ON usage_logs
FOR EACH ROW
BEGIN
    INSERT INTO deleted_logs_history (log_id, user_id, appliance_id, usage_date, hours_used, units_consumed)
    VALUES (OLD.log_id, OLD.user_id, OLD.appliance_id, OLD.usage_date, OLD.hours_used, OLD.units_consumed);
END//
DELIMITER ;

-- SEED DATA

-- Insert tariff slabs (progressive pricing)
INSERT INTO tariff_slabs (lower_limit, upper_limit, base_rate, additional_rate) VALUES
(0, 100, 0, 5),           -- 0-100 units: 5 per unit
(101, 200, 500, 10),      -- 101-200 units: 500 + 10 per unit over 100
(201, 300, 1500, 15),     -- 201-300 units: 1500 + 15 per unit over 200
(301, NULL, 3000, 20);    -- 301+ units: 3000 + 20 per unit over 300

-- Insert test user (password: test123)
INSERT INTO users (username, password, email, full_name) VALUES
('testuser', '81dc9bdb52d04dc20036dbd8313ed055', 'test@example.com', 'Test User');

-- Insert sample appliances for test user
INSERT INTO appliances (user_id, appliance_name, wattage, is_active) VALUES
(1, 'Air Conditioner', 2000, 1),
(1, 'Refrigerator', 500, 1),
(1, 'Washing Machine', 1500, 1),
(1, 'Electric Heater', 3000, 1),
(1, 'Television', 100, 1);

-- Insert sample usage logs
INSERT INTO usage_logs (user_id, appliance_id, usage_date, hours_used, units_consumed, estimated_bill) VALUES
(1, 1, CURDATE(), 4, 8, 40),
(1, 2, CURDATE(), 8, 4, 20),
(1, 3, CURDATE(), 1, 1.5, 7.5),
(1, 4, CURDATE(), 2, 6, 30),
(1, 5, CURDATE(), 3, 0.3, 1.5);
