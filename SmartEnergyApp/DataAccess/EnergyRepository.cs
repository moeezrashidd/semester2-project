using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class EnergyRepository
    {
        private readonly DbConnection _db;

        public EnergyRepository()
        {
            _db = new DbConnection();
        }

        public List<EnergyData> GetAllEnergyData()
        {
            List<EnergyData> energyList = new List<EnergyData>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, energy_consumed_kwh as ConsumptionKwh, start_time as RecordDate FROM usage_logs";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                energyList.Add(new EnergyData
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    ConsumptionKwh = Convert.ToDecimal(reader["ConsumptionKwh"]),
                                    RecordDate = Convert.ToDateTime(reader["RecordDate"]),
                                    UserId = 1
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAllEnergyData: {ex.Message}");
            }
            return energyList;
        }

        public List<EnergyData> GetEnergyDataByUserId(int userId)
        {
            List<EnergyData> energyList = new List<EnergyData>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT ul.id, ul.energy_consumed_kwh as ConsumptionKwh, ul.start_time as RecordDate, ul.user_id
                        FROM usage_logs ul
                        WHERE ul.user_id = @userId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                energyList.Add(new EnergyData
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    ConsumptionKwh = Convert.ToDecimal(reader["ConsumptionKwh"]),
                                    RecordDate = Convert.ToDateTime(reader["RecordDate"]),
                                    UserId = userId
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetEnergyDataByUserId: {ex.Message}");
            }
            return energyList;
        }
    }
}
