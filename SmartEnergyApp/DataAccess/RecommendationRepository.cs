using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class RecommendationRepository
    {
        private readonly DbConnection _db;

        public RecommendationRepository()
        {
            _db = new DbConnection();
        }

        public List<Recommendation> GetByUserId(int userId)
        {
            var list = new List<Recommendation>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, user_id, house_id, recommendation_text, potential_savings, 
                                            priority, is_implemented, created_at 
                                     FROM recommendations WHERE user_id = @userId 
                                     ORDER BY priority DESC, created_at DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapRecommendation(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching recommendations: {ex.Message}");
            }
            return list;
        }

        public List<Recommendation> GetByHouseId(int houseId)
        {
            var list = new List<Recommendation>();
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, user_id, house_id, recommendation_text, potential_savings, 
                                            priority, is_implemented, created_at 
                                     FROM recommendations WHERE house_id = @houseId 
                                     ORDER BY priority DESC, created_at DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@houseId", houseId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapRecommendation(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching recommendations: {ex.Message}");
            }
            return list;
        }

        public int Insert(Recommendation rec)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO recommendations (user_id, house_id, recommendation_text, potential_savings, priority, is_implemented)
                                     VALUES (@userId, @houseId, @text, @savings, @priority, 0);
                                     SELECT LAST_INSERT_ID();";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", rec.UserId);
                        cmd.Parameters.AddWithValue("@houseId", rec.HouseId);
                        cmd.Parameters.AddWithValue("@text", rec.RecommendationText);
                        cmd.Parameters.AddWithValue("@savings", rec.PotentialSavings);
                        cmd.Parameters.AddWithValue("@priority", rec.Priority ?? "MEDIUM");
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inserting recommendation: {ex.Message}");
                return 0;
            }
        }

        public bool MarkImplemented(int id)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE recommendations SET is_implemented = 1 WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error marking recommendation: {ex.Message}");
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using (MySqlConnection conn = _db.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM recommendations WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting recommendation: {ex.Message}");
                return false;
            }
        }

        private Recommendation MapRecommendation(MySqlDataReader reader)
        {
            return new Recommendation
            {
                Id = reader.GetInt32("id"),
                UserId = reader.GetInt32("user_id"),
                HouseId = reader.IsDBNull(reader.GetOrdinal("house_id")) ? 0 : reader.GetInt32("house_id"),
                RecommendationText = reader.GetString("recommendation_text"),
                PotentialSavings = reader.IsDBNull(reader.GetOrdinal("potential_savings")) ? 0m : reader.GetDecimal("potential_savings"),
                Priority = reader.GetString("priority"),
                IsImplemented = reader.GetBoolean("is_implemented"),
                CreatedAt = reader.GetDateTime("created_at")
            };
        }
    }
}
