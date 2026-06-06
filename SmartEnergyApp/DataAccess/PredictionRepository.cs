using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class PredictionRepository
    {
        public List<Prediction> GetPredictionsByUserId(int userId)
        {
            List<Prediction> list = new List<Prediction>();
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT p.idpredictions, p.Month, p.Year, p.PredictedUnits, p.predictedAmount, p.Houses_idHouses 
                        FROM predictions p
                        JOIN Houses h ON p.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId
                        ORDER BY p.Year DESC, p.Month DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Prediction
                                {
                                    idpredictions = reader.GetInt32("idpredictions"),
                                    Month = reader.GetInt32("Month"),
                                    Year = reader.GetInt32("Year"),
                                    PredictedUnits = reader.GetFloat("PredictedUnits"),
                                    predictedAmount = reader.GetFloat("predictedAmount"),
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

        public void SavePrediction(Prediction prediction)
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO predictions (Month, Year, PredictedUnits, predictedAmount, Houses_idHouses) 
                        VALUES (@month, @year, @units, @amount, @houseId)
                        ON DUPLICATE KEY UPDATE PredictedUnits = @units, predictedAmount = @amount";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@month", prediction.Month);
                        cmd.Parameters.AddWithValue("@year", prediction.Year);
                        cmd.Parameters.AddWithValue("@units", prediction.PredictedUnits);
                        cmd.Parameters.AddWithValue("@amount", prediction.predictedAmount);
                        cmd.Parameters.AddWithValue("@houseId", prediction.Houses_idHouses);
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
