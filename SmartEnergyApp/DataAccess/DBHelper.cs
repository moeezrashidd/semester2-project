using System;
using MySql.Data.MySqlClient;

namespace SmartEnergyApp.DataAccess
{
    public static class DBHelper
    {
        private static readonly string ConnectionString = "Server=localhost;Port=3306;Database=smartenergy;Uid=root;Pwd=root;SslMode=None;AllowPublicKeyRetrieval=True;";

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
                    try
                    {
                        cmd.CommandText = "SET FOREIGN_KEY_CHECKS = 0;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS predictions;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS recommendations;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS bills;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS UsageLogs;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS appliances;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS meters;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS tariff_slabs;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS tariff_types;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS applianceCategories;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS houses;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DROP TABLE IF EXISTS users;";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "SET FOREIGN_KEY_CHECKS = 1;";
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Drop tables warning: {ex.Message}");
                    }

                    // 1. Create users table first (no dependencies)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS users (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        username VARCHAR(50) NOT NULL UNIQUE,
                        email VARCHAR(100) NOT NULL UNIQUE,
                        password_hash VARCHAR(255) NOT NULL,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "SELECT COUNT(*) FROM users";
                    object userCount = cmd.ExecuteScalar();
                    if (userCount != null && userCount != DBNull.Value && Convert.ToInt32(userCount) == 0)
                    {
                        cmd.CommandText = @"
                        INSERT INTO users (username, email, password_hash) VALUES
                        ('alice', 'alice@example.com', 'root'),
                        ('bob', 'bob@example.com', 'root'),
                        ('charlie', 'charlie@example.com', 'root');";
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Create houses table (depends on users)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS houses (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        user_id INT NOT NULL,
                        house_name VARCHAR(100) NOT NULL,
                        address VARCHAR(200) NOT NULL,
                        sqft DECIMAL(10,2) NOT NULL,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // 3. Create applianceCategories table (no dependencies)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS applianceCategories (
                        idapplianceCategories INT AUTO_INCREMENT PRIMARY KEY,
                        categoryName VARCHAR(100) NOT NULL UNIQUE
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    INSERT IGNORE INTO applianceCategories (categoryName) VALUES
                    ('Air Conditioner'), ('Refrigerator'), ('Heater'), 
                    ('Television'), ('Washer'), ('Lighting'), ('Electronics'), 
                    ('Fan'), ('Kitchen Appliance'), ('Other');";
                    cmd.ExecuteNonQuery();

                    // 4. Create tariff_types table (no dependencies)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS tariff_types (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        name VARCHAR(50) NOT NULL UNIQUE,
                        rate_per_unit DECIMAL(10,4) NOT NULL,
                        description TEXT NULL
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    INSERT IGNORE INTO tariff_types (id, name, rate_per_unit, description) VALUES
                    (1, 'Residential Peak', 8.50, 'Peak hour rates 6 AM - 10 PM'),
                    (2, 'Residential Off-Peak', 4.25, 'Off-peak hour rates 10 PM - 6 AM'),
                    (3, 'Commercial', 12.00, 'Commercial establishment rates'),
                    (4, 'Industrial', 9.50, 'Industrial zone rates'),
                    (5, 'EV Charging', 11.00, 'Electric vehicle special tariff');";
                    cmd.ExecuteNonQuery();

                    // 5. Create tariff_slabs table (depends on tariff_types)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS tariff_slabs (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        tariff_type_id INT NOT NULL,
                        unit_from DECIMAL(10,2) NOT NULL,
                        unit_to DECIMAL(10,2) NOT NULL,
                        rate_per_unit DECIMAL(10,4) NOT NULL,
                        FOREIGN KEY (tariff_type_id) REFERENCES tariff_types(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    INSERT IGNORE INTO tariff_slabs (tariff_type_id, unit_from, unit_to, rate_per_unit) VALUES
                    (1, 0, 50, 3.95), (1, 51, 100, 7.74), (1, 101, 200, 10.06), (1, 201, 9999, 14.63),
                    (2, 0, 50, 2.50), (2, 51, 100, 4.50), (2, 101, 200, 6.50), (2, 201, 9999, 8.50),
                    (3, 0, 200, 10.00), (3, 201, 500, 12.00), (3, 501, 9999, 15.00),
                    (4, 0, 1000, 8.00), (4, 1001, 5000, 9.50), (4, 5001, 9999, 11.00),
                    (5, 0, 300, 9.00), (5, 301, 800, 11.00), (5, 801, 9999, 13.00);";
                    cmd.ExecuteNonQuery();

                    // 6. Create appliances table (depends on applianceCategories and houses)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS appliances (
                        idappliances INT AUTO_INCREMENT PRIMARY KEY,
                        Name VARCHAR(100) NOT NULL,
                        Quantity INT NOT NULL DEFAULT 1,
                        PowerWatts DECIMAL(10,2) NOT NULL,
                        applianceCategories_idapplianceCategories INT NOT NULL,
                        Houses_idHouses INT NOT NULL,
                        FOREIGN KEY (applianceCategories_idapplianceCategories) REFERENCES applianceCategories(idapplianceCategories) ON DELETE RESTRICT,
                        FOREIGN KEY (Houses_idHouses) REFERENCES houses(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // 7. Create meters table (depends on houses and tariff_types)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS meters (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        house_id INT NOT NULL,
                        meter_number VARCHAR(50) NOT NULL UNIQUE,
                        tariff_type INT NOT NULL,
                        connection_date DATE NOT NULL,
                        is_active TINYINT DEFAULT 1,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        FOREIGN KEY (tariff_type) REFERENCES tariff_types(id) ON DELETE RESTRICT
                    );";
                    cmd.ExecuteNonQuery();

                    // 8. Create UsageLogs table (depends on appliances)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS UsageLogs (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        UsageDate DATE NOT NULL,
                        HoursUsed DECIMAL(5,2) NOT NULL,
                        UnitsConsumed DECIMAL(10,4) NOT NULL,
                        appliances_idappliances INT NOT NULL,
                        FOREIGN KEY (appliances_idappliances) REFERENCES appliances(idappliances) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // 9. Create bills table (depends on meters)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS bills (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        meter_id INT NOT NULL,
                        billing_month DATE NOT NULL,
                        units_consumed DECIMAL(10,4) NOT NULL,
                        amount DECIMAL(10,2) NOT NULL,
                        due_date DATE NOT NULL,
                        paid_status TINYINT DEFAULT 0,
                        FOREIGN KEY (meter_id) REFERENCES meters(id) ON DELETE CASCADE,
                        UNIQUE KEY uk_meter_month (meter_id, billing_month)
                    );";
                    cmd.ExecuteNonQuery();

                    // 10. Create predictions table (depends on houses and meters)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS predictions (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        house_id INT NOT NULL,
                        meter_id INT NOT NULL,
                        predicted_month DATE NOT NULL,
                        predicted_units DECIMAL(10,2) NOT NULL,
                        predicted_amount DECIMAL(10,2) NOT NULL,
                        confidence DECIMAL(5,2) DEFAULT 85.00,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        FOREIGN KEY (meter_id) REFERENCES meters(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // 11. Create recommendations table (depends on houses and meters)
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS recommendations (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        house_id INT NOT NULL,
                        meter_id INT NOT NULL,
                        recommendation_text TEXT NOT NULL,
                        potential_savings DECIMAL(10,2),
                        created_date DATE NOT NULL,
                        is_implemented TINYINT DEFAULT 0,
                        FOREIGN KEY (house_id) REFERENCES houses(id) ON DELETE CASCADE,
                        FOREIGN KEY (meter_id) REFERENCES meters(id) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();

                    // Insert sample data
                    cmd.CommandText = @"
                    INSERT IGNORE INTO houses (user_id, house_name, address, sqft) VALUES
                    (1, 'Main House', '123 Main St', 2000.00),
                    (2, 'Beach House', '456 Ocean Ave', 1500.00),
                    (3, 'City Apartment', '789 Urban Lane', 900.00);";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    INSERT IGNORE INTO meters (house_id, meter_number, tariff_type, connection_date, is_active) VALUES
                    (1, 'MTR10001', 1, '2024-01-01', 1),
                    (1, 'MTR10002', 2, '2024-06-15', 1),
                    (2, 'MTR10003', 1, '2024-03-10', 1),
                    (3, 'MTR10004', 2, '2024-05-20', 1);";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    INSERT IGNORE INTO appliances (Name, Quantity, PowerWatts, applianceCategories_idapplianceCategories, Houses_idHouses) VALUES
                    ('Living Room AC', 1, 1500, 1, 1),
                    ('Refrigerator', 1, 400, 2, 1),
                    ('LED TV', 2, 120, 4, 1),
                    ('Ceiling Fan', 3, 75, 8, 1),
                    ('Kitchen AC', 1, 1200, 1, 2),
                    ('Washing Machine', 1, 800, 5, 2),
                    ('Water Heater', 1, 2000, 3, 3),
                    ('Microwave', 1, 1200, 9, 3);";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    INSERT IGNORE INTO UsageLogs (UsageDate, HoursUsed, UnitsConsumed, appliances_idappliances) VALUES
                    ('2026-06-01', 8, 12.00, 1),
                    ('2026-06-01', 24, 9.60, 2),
                    ('2026-06-01', 5, 0.60, 3),
                    ('2026-06-01', 12, 0.90, 4),
                    ('2026-06-02', 6, 7.20, 5),
                    ('2026-06-02', 1.5, 1.20, 6),
                    ('2026-06-02', 0.5, 1.00, 7),
                    ('2026-06-02', 0.3, 0.36, 8);";
                    cmd.ExecuteNonQuery();

                    Console.WriteLine("✅ Database initialized successfully!");
                }
            }
        }
    }
}
