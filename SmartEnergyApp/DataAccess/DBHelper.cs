using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace SmartEnergyApp.DataAccess
{
    public static class DBHelper
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["MySqlConn"]?.ConnectionString
            ?? "Server=mysql-ece662f-smartenergyapp-092a.j.aivencloud.com;Port=21243;Database=defaultdb;Uid=avnadmin;Pwd=AVNS_f2OLWDH0hIaxQuP6EeV;SslMode=Required;AllowPublicKeyRetrieval=True;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static void EnsureDatabaseCreated()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    // ── 1. users ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS users (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        username VARCHAR(50) NOT NULL UNIQUE,
                        password_hash VARCHAR(255) NOT NULL,
                        email VARCHAR(100) NOT NULL UNIQUE,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                        INDEX idx_username (username),
                        INDEX idx_email (email)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 2. tariff_types ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS tariff_types (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        name VARCHAR(45) NOT NULL,
                        description VARCHAR(45)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 3. tariff_slabs ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS tariff_slabs (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        slab_name VARCHAR(50) NOT NULL,
                        min_units DECIMAL(10, 2) NOT NULL,
                        max_units DECIMAL(10, 2) NULL,
                        rate_per_unit DECIMAL(10, 2) NOT NULL,
                        tariff_type_id INT,
                        CONSTRAINT chk_units CHECK (max_units IS NULL OR max_units > min_units),
                        FOREIGN KEY (tariff_type_id) REFERENCES tariff_types(id)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 4. appliance_categories ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS appliance_categories (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        category_name VARCHAR(45) NOT NULL
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 5. houses ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS houses (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT NOT NULL,
                        house_name VARCHAR(45) NOT NULL,
                        meter_number VARCHAR(45),
                        address VARCHAR(100),
                        tariff_type_id INT,
                        monthly_budget DECIMAL(10,2) DEFAULT 0,
                        scheduler_mode VARCHAR(10) DEFAULT 'DAILY',
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (tariff_type_id) REFERENCES tariff_types(id)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 6. meters ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS meters (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        house_id INT NOT NULL,
                        meter_serial VARCHAR(45) NOT NULL,
                        current_reading DECIMAL(10,2) DEFAULT 0,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 7. appliances ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS appliances (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT NOT NULL,
                        house_id INT NOT NULL,
                        category_id INT,
                        name VARCHAR(100) NOT NULL,
                        type VARCHAR(50) NOT NULL,
                        power_rating_watts DECIMAL(10, 2) NOT NULL,
                        avg_daily_hours DECIMAL(10, 2) DEFAULT 0,
                        is_active TINYINT(1) DEFAULT 1,
                        scheduler_enabled TINYINT(1) DEFAULT 0,
                        scheduler_interval_minutes INT DEFAULT 60,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        FOREIGN KEY (category_id) REFERENCES appliance_categories(id),
                        CONSTRAINT chk_power_rating CHECK (power_rating_watts > 0),
                        INDEX idx_user_id (user_id),
                        INDEX idx_house_id (house_id)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── Schema migrations for existing databases ──
                    try
                    {
                        cmd.CommandText = "SHOW COLUMNS FROM appliances LIKE 'scheduler_enabled';";
                        object hasCol = cmd.ExecuteScalar();
                        if (hasCol == null)
                        {
                            cmd.CommandText = "ALTER TABLE appliances ADD COLUMN scheduler_enabled TINYINT(1) DEFAULT 0 AFTER is_active;";
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Migration exception (scheduler_enabled): {ex.Message}");
                    }

                    try
                    {
                        cmd.CommandText = "SHOW COLUMNS FROM appliances LIKE 'scheduler_interval_minutes';";
                        object hasCol = cmd.ExecuteScalar();
                        if (hasCol == null)
                        {
                            cmd.CommandText = "ALTER TABLE appliances ADD COLUMN scheduler_interval_minutes INT DEFAULT 60 AFTER scheduler_enabled;";
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Migration exception (scheduler_interval_minutes): {ex.Message}");
                    }

                    // ── 8. usage_logs ──
                    cmd.CommandText = @"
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
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 9. monthly_summary ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS monthly_summary (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT NOT NULL,
                        house_id INT,
                        billing_month DATE NOT NULL,
                        total_energy_kwh DECIMAL(10, 2) NOT NULL DEFAULT 0,
                        estimated_cost DECIMAL(10, 2) NOT NULL DEFAULT 0,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        UNIQUE KEY uq_user_house_month (user_id, house_id, billing_month),
                        INDEX idx_summary_month (billing_month)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 10. deleted_logs_history ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS deleted_logs_history (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        log_id INT NOT NULL,
                        appliance_id INT NOT NULL,
                        user_id INT NOT NULL,
                        deleted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        reason VARCHAR(255) NULL,
                        INDEX idx_deleted_user_id (user_id),
                        INDEX idx_deleted_appliance_id (appliance_id)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 11. predictions ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS predictions (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT NOT NULL,
                        house_id INT,
                        predicted_month DATE NOT NULL,
                        predicted_units DECIMAL(10, 2) NOT NULL,
                        predicted_amount DECIMAL(10, 2) NOT NULL,
                        confidence DECIMAL(5, 2) DEFAULT 85.00,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        UNIQUE KEY uk_user_house_month (user_id, house_id, predicted_month)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 12. recommendations ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS recommendations (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT NOT NULL,
                        house_id INT,
                        recommendation_text TEXT NOT NULL,
                        potential_savings DECIMAL(10, 2),
                        priority VARCHAR(20) DEFAULT 'MEDIUM',
                        is_implemented TINYINT DEFAULT 0,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 13. usage_schedules ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS usage_schedules (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        appliance_id INT NOT NULL,
                        start_time VARCHAR(10) NOT NULL,
                        end_time VARCHAR(10) NOT NULL,
                        days_of_week VARCHAR(100) NOT NULL,
                        is_active TINYINT DEFAULT 1,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (appliance_id) REFERENCES appliances(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 14. daily_logs ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS daily_logs (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT,
                        house_id INT NOT NULL,
                        meter_id INT,
                        log_date DATE NOT NULL,
                        kwh_consumed DECIMAL(10, 4) NOT NULL,
                        total_cost DECIMAL(10, 2) NOT NULL,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        FOREIGN KEY (meter_id) REFERENCES meters(id) ON DELETE SET NULL,
                        INDEX idx_log_date (log_date)
                    );";
                    cmd.ExecuteNonQuery();

                    // ── 15. budget_alerts ──
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS budget_alerts (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT,
                        house_id INT NOT NULL,
                        cumulative_cost DECIMAL(10, 2) NOT NULL,
                        budget_threshold DECIMAL(10, 2) NOT NULL,
                        percent_used DECIMAL(5, 2) NOT NULL,
                        is_triggered TINYINT DEFAULT 0,
                        triggered_at DATETIME NOT NULL,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // ── Seed Data ──
                    cmd.CommandText = "SELECT COUNT(*) FROM users";
                    object userCount = cmd.ExecuteScalar();
                    if (userCount != null && userCount != DBNull.Value && Convert.ToInt32(userCount) == 0)
                    {
                        // Tariff Types
                        cmd.CommandText = @"
                        INSERT INTO tariff_types (name, description) VALUES
                        ('Residential', 'Home/residential usage'),
                        ('Commercial', 'Business/commercial usage'),
                        ('Industrial', 'Industrial/factory usage');";
                        cmd.ExecuteNonQuery();

                        // Tariff Slabs
                        cmd.CommandText = @"
                        INSERT INTO tariff_slabs (slab_name, min_units, max_units, rate_per_unit, tariff_type_id) VALUES
                        ('Lifeline', 0, 50, 3.95, 1),
                        ('Low Usage', 51, 100, 7.74, 1),
                        ('Moderate Usage', 101, 200, 10.06, 1),
                        ('High Usage', 201, NULL, 14.63, 1);";
                        cmd.ExecuteNonQuery();

                        // Appliance Categories
                        cmd.CommandText = @"
                        INSERT INTO appliance_categories (category_name) VALUES
                        ('Cooling'),
                        ('Heating'),
                        ('Lighting'),
                        ('Kitchen'),
                        ('Laundry');";
                        cmd.ExecuteNonQuery();

                        // Test User
                        cmd.CommandText = @"
                        INSERT INTO users (username, password_hash, email) VALUES
                        ('testuser', 'hashed_password_placeholder', 'testuser@example.com');";
                        cmd.ExecuteNonQuery();

                        // Sample House
                        cmd.CommandText = @"
                        INSERT INTO houses (user_id, house_name, meter_number, address, tariff_type_id, monthly_budget, scheduler_mode) VALUES
                        (1, 'My Home', 'MTR-001', '123 Main Street', 1, 5000.00, 'DAILY');";
                        cmd.ExecuteNonQuery();

                        // Sample Meter
                        cmd.CommandText = @"
                        INSERT INTO meters (house_id, meter_serial, current_reading) VALUES
                        (1, 'MTR-SERIAL-001', 0.00);";
                        cmd.ExecuteNonQuery();

                        // Appliances
                        cmd.CommandText = @"
                        INSERT INTO appliances (user_id, house_id, category_id, name, type, power_rating_watts, avg_daily_hours) VALUES
                        (1, 1, 1, 'Living Room AC', 'Air Conditioner', 1500.00, 8.00),
                        (1, 1, 4, 'Kitchen Refrigerator', 'Refrigerator', 400.00, 24.00),
                        (1, 1, 2, 'Master Bedroom Heater', 'Heater', 2000.00, 4.00),
                        (1, 1, 3, 'LED TV 55 Inch', 'Television', 120.00, 6.00),
                        (1, 1, 5, 'Washing Machine', 'Washer', 800.00, 1.50);";
                        cmd.ExecuteNonQuery();

                        // Predictions
                        cmd.CommandText = @"
                        INSERT INTO predictions (user_id, house_id, predicted_month, predicted_units, predicted_amount, confidence) VALUES
                        (1, 1, '2026-07-01', 280.50, 2815.00, 87.50),
                        (1, 1, '2026-08-01', 295.75, 2958.00, 85.00);";
                        cmd.ExecuteNonQuery();

                        // Recommendations
                        cmd.CommandText = @"
                        INSERT INTO recommendations (user_id, house_id, recommendation_text, potential_savings, priority) VALUES
                        (1, 1, 'Replace AC filter monthly to improve efficiency', 150.00, 'HIGH'),
                        (1, 1, 'Use LED bulbs instead of incandescent lights', 200.00, 'HIGH'),
                        (1, 1, 'Set thermostat 2 degrees lower during night hours', 180.00, 'MEDIUM');";
                        cmd.ExecuteNonQuery();

                        // Usage Schedules
                        cmd.CommandText = @"
                        INSERT INTO usage_schedules (appliance_id, start_time, end_time, days_of_week, is_active) VALUES
                        (1, '09:00', '17:00', 'Monday,Tuesday,Wednesday,Thursday,Friday', 1),
                        (2, '00:00', '23:59', 'Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday', 1);";
                        cmd.ExecuteNonQuery();

                        // Daily Logs
                        cmd.CommandText = @"
                        INSERT INTO daily_logs (user_id, house_id, meter_id, log_date, kwh_consumed, total_cost) VALUES
                        (1, 1, 1, '2026-06-01', 12.50, 125.00),
                        (1, 1, 1, '2026-06-02', 15.30, 153.00),
                        (1, 1, 1, '2026-06-03', 10.80, 108.00);";
                        cmd.ExecuteNonQuery();

                        // Budget Alerts
                        cmd.CommandText = @"
                        INSERT INTO budget_alerts (user_id, house_id, cumulative_cost, budget_threshold, percent_used, is_triggered, triggered_at) VALUES
                        (1, 1, 250.00, 500.00, 50.00, 0, '2026-06-01 10:00:00'),
                        (1, 1, 450.00, 500.00, 90.00, 1, '2026-06-05 10:00:00');";
                        cmd.ExecuteNonQuery();
                    }

                    Console.WriteLine("Database initialized successfully with all tables and seed data!");
                }
            }
        }
    }
}
