using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class HouseRepository
    {
        private readonly DbConnection _db;

        public HouseRepository()
        {
            _db = new DbConnection();
        }

        public List<House> GetHousesByUserId(int userId)
        {
            var houses = new List<House>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, user_id, house_name, meter_number, address, 
                                            tariff_type_id, monthly_budget, scheduler_mode, created_at 
                                     FROM houses WHERE user_id = @userId ORDER BY created_at DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                houses.Add(MapHouse(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching houses: {ex.Message}");
            }
            return houses;
        }

        public DataTable GetHousesAsDataTable(int userId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT h.id, h.house_name AS 'House Name', h.address AS 'Address', 
                                            h.meter_number AS 'Meter No', 
                                            IFNULL(t.name, 'N/A') AS 'Tariff Type',
                                            h.monthly_budget AS 'Budget', h.scheduler_mode AS 'Scheduler'
                                     FROM houses h
                                     LEFT JOIN tariff_types t ON h.tariff_type_id = t.id
                                     WHERE h.user_id = @userId ORDER BY h.created_at DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching houses: {ex.Message}");
            }
            return dt;
        }

        public House GetHouseById(int houseId)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, user_id, house_name, meter_number, address, 
                                            tariff_type_id, monthly_budget, scheduler_mode, created_at 
                                     FROM houses WHERE id = @houseId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@houseId", houseId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapHouse(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching house: {ex.Message}");
            }
            return null;
        }

        public int CreateHouse(House house)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO houses (user_id, house_name, meter_number, address, tariff_type_id, monthly_budget, scheduler_mode)
                                     VALUES (@userId, @name, @meter, @address, @tariffTypeId, @budget, @schedulerMode);
                                     SELECT LAST_INSERT_ID();";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", house.UserId);
                        cmd.Parameters.AddWithValue("@name", house.Name);
                        cmd.Parameters.AddWithValue("@meter", (object)house.MeterNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@address", (object)house.Address ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@tariffTypeId", house.TariffTypeId.HasValue ? (object)house.TariffTypeId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@budget", house.MonthlyBudget);
                        cmd.Parameters.AddWithValue("@schedulerMode", house.SchedulerMode ?? "DAILY");
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating house: {ex.Message}");
                return 0;
            }
        }

        public bool UpdateHouse(House house)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE houses SET house_name = @name, meter_number = @meter, address = @address, 
                                            tariff_type_id = @tariffTypeId, monthly_budget = @budget, scheduler_mode = @schedulerMode
                                     WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", house.Id);
                        cmd.Parameters.AddWithValue("@name", house.Name);
                        cmd.Parameters.AddWithValue("@meter", (object)house.MeterNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@address", (object)house.Address ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@tariffTypeId", house.TariffTypeId.HasValue ? (object)house.TariffTypeId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@budget", house.MonthlyBudget);
                        cmd.Parameters.AddWithValue("@schedulerMode", house.SchedulerMode ?? "DAILY");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating house: {ex.Message}");
                return false;
            }
        }

        public bool DeleteHouse(int houseId)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM houses WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", houseId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting house: {ex.Message}");
                return false;
            }
        }

        public bool UpdateSchedulerMode(int houseId, string mode)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE houses SET scheduler_mode = @mode WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", houseId);
                        cmd.Parameters.AddWithValue("@mode", mode);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating scheduler mode: {ex.Message}");
                return false;
            }
        }

        private House MapHouse(MySqlDataReader reader)
        {
            return new House
            {
                Id = reader.GetInt32("id"),
                UserId = reader.GetInt32("user_id"),
                Name = reader.GetString("house_name"),
                MeterNumber = reader.IsDBNull(reader.GetOrdinal("meter_number")) ? null : reader.GetString("meter_number"),
                Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
                TariffTypeId = reader.IsDBNull(reader.GetOrdinal("tariff_type_id")) ? (int?)null : reader.GetInt32("tariff_type_id"),
                MonthlyBudget = reader.GetDecimal("monthly_budget"),
                SchedulerMode = reader.GetString("scheduler_mode"),
                CreatedAt = reader.GetDateTime("created_at")
            };
        }
    }
}
