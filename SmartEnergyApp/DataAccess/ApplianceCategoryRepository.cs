using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class ApplianceCategoryRepository
    {
        private readonly DbConnection _db;

        public ApplianceCategoryRepository()
        {
            _db = new DbConnection();
        }

        public List<ApplianceCategory> GetAllCategories()
        {
            var categories = new List<ApplianceCategory>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, category_name FROM appliance_categories ORDER BY category_name";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                categories.Add(new ApplianceCategory
                                {
                                    Id = reader.GetInt32("id"),
                                    CategoryName = reader.GetString("category_name")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching categories: {ex.Message}");
            }
            return categories;
        }
    }
}
