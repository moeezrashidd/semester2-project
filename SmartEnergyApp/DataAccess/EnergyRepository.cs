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
                    string query = "SELECT id, UnitsConsumed as ConsumptionKwh, UsageDate as RecordDate FROM UsageLogs";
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
                        SELECT ul.id, ul.UnitsConsumed as ConsumptionKwh, ul.UsageDate as RecordDate, a.Houses_idHouses
                        FROM UsageLogs ul
                        JOIN appliances a ON ul.appliances_idappliances = a.idappliances
                        JOIN houses h ON a.Houses_idHouses = h.id
                        WHERE h.user_id = @userId";
                    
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
