using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class TariffTypeRepository
    {
        private readonly DbConnection _db;

        public TariffTypeRepository()
        {
            _db = new DbConnection();
        }

        public List<TariffType> GetAllTariffTypes()
        {
            var types = new List<TariffType>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, name, description FROM tariff_types ORDER BY id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                types.Add(new TariffType
                                {
                                    Id = reader.GetInt32("id"),
                                    Name = reader.GetString("name"),
                                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching tariff types: {ex.Message}");
            }
            return types;
        }
    }
}
