using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class MeterRepository
    {
        private readonly DbConnection _db;

        public MeterRepository()
        {
            _db = new DbConnection();
        }

        public Meter GetMeterByHouseId(int houseId)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, house_id, meter_serial, current_reading, created_at
                                     FROM meters WHERE house_id = @houseId LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@houseId", houseId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Meter
                                {
                                    Id = reader.GetInt32("id"),
                                    HouseId = reader.GetInt32("house_id"),
                                    MeterSerial = reader.GetString("meter_serial"),
                                    CurrentReading = reader.GetDecimal("current_reading"),
                                    CreatedAt = reader.GetDateTime("created_at")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching meter: {ex.Message}");
            }
            return null;
        }

        public Meter GetMeterById(int meterId)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, house_id, meter_serial, current_reading, created_at
                                     FROM meters WHERE id = @meterId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@meterId", meterId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Meter
                                {
                                    Id = reader.GetInt32("id"),
                                    HouseId = reader.GetInt32("house_id"),
                                    MeterSerial = reader.GetString("meter_serial"),
                                    CurrentReading = reader.GetDecimal("current_reading"),
                                    CreatedAt = reader.GetDateTime("created_at")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching meter: {ex.Message}");
            }
            return null;
        }

        public int CreateMeter(Meter meter)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO meters (house_id, meter_serial, current_reading)
                                     VALUES (@houseId, @serial, @reading);
                                     SELECT LAST_INSERT_ID();";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@houseId", meter.HouseId);
                        cmd.Parameters.AddWithValue("@serial", meter.MeterSerial);
                        cmd.Parameters.AddWithValue("@reading", meter.CurrentReading);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating meter: {ex.Message}");
                return 0;
            }
        }

        public bool UpdateMeter(Meter meter)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE meters SET meter_serial = @serial, current_reading = @reading
                                     WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", meter.Id);
                        cmd.Parameters.AddWithValue("@serial", meter.MeterSerial);
                        cmd.Parameters.AddWithValue("@reading", meter.CurrentReading);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating meter: {ex.Message}");
                return false;
            }
        }

        public bool DeleteMeter(int meterId)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM meters WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", meterId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting meter: {ex.Message}");
                return false;
            }
        }

        public bool UpdateReading(int meterId, decimal newReading)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE meters SET current_reading = @reading WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", meterId);
                        cmd.Parameters.AddWithValue("@reading", newReading);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating meter reading: {ex.Message}");
                return false;
            }
        }
    }
}
