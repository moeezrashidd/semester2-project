using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class RecommendationRepository
    {
        public List<Recommendation> GetRecommendationsByUserId(int userId)
        {
            List<Recommendation> list = new List<Recommendation>();
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT r.idRecommendations, r.message, r.priority, r.DateCreated, r.Houses_idHouses 
                        FROM Recommendations r
                        JOIN Houses h ON r.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId
                        ORDER BY 
                            CASE r.priority 
                                WHEN 'High' THEN 1 
                                WHEN 'Medium' THEN 2 
                                ELSE 3 
                            END, 
                            r.DateCreated DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Recommendation
                                {
                                    idRecommendations = reader.GetInt32("idRecommendations"),
                                    message = reader.GetString("message"),
                                    priority = reader.GetString("priority"),
                                    DateCreated = reader.GetDateTime("DateCreated"),
                                    Houses_idHouses = reader.GetInt32("Houses_idHouses")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Suppress or log
            }
            return list;
        }

        public void SaveRecommendation(Recommendation recommendation)
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Recommendations (message, priority, DateCreated, Houses_idHouses) 
                        VALUES (@message, @priority, @dateCreated, @houseId)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@message", recommendation.message);
                        cmd.Parameters.AddWithValue("@priority", recommendation.priority);
                        cmd.Parameters.AddWithValue("@dateCreated", recommendation.DateCreated);
                        cmd.Parameters.AddWithValue("@houseId", recommendation.Houses_idHouses);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                // Suppress or log
            }
        }
    }
}
