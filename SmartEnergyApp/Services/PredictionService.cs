using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class PredictionService
    {
        public List<Prediction> GetUserPredictions(int userId)
        {
            var predictions = new List<Prediction>();
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, user_id, house_id, predicted_month, predicted_units, predicted_amount, confidence 
                                     FROM predictions WHERE user_id = @userId ORDER BY predicted_month DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                predictions.Add(new Prediction
                                {
                                    Id = reader.GetInt32("id"),
                                    UserId = reader.GetInt32("user_id"),
                                    HouseId = reader.GetInt32("house_id"),
                                    PredictedMonth = reader.GetDateTime("predicted_month"),
                                    PredictedUnits = reader.GetDecimal("predicted_units"),
                                    PredictedAmount = reader.GetDecimal("predicted_amount"),
                                    Confidence = reader.GetDecimal("confidence")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching predictions: {ex.Message}");
            }
            return predictions;
        }

        public List<Prediction> GetHousePredictions(int houseId)
        {
            var predictions = new List<Prediction>();
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT id, user_id, house_id, predicted_month, predicted_units, predicted_amount, confidence 
                                     FROM predictions WHERE house_id = @houseId ORDER BY predicted_month DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@houseId", houseId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                predictions.Add(new Prediction
                                {
                                    Id = reader.GetInt32("id"),
                                    UserId = reader.GetInt32("user_id"),
                                    HouseId = reader.GetInt32("house_id"),
                                    PredictedMonth = reader.GetDateTime("predicted_month"),
                                    PredictedUnits = reader.GetDecimal("predicted_units"),
                                    PredictedAmount = reader.GetDecimal("predicted_amount"),
                                    Confidence = reader.GetDecimal("confidence")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching predictions: {ex.Message}");
            }
            return predictions;
        }

        public Prediction GeneratePrediction(int userId, int houseId)
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    
                    // Get total consumption from last 30 days
                    string avgQuery = @"SELECT COALESCE(SUM(kwh_consumed), 0) FROM daily_logs 
                                        WHERE house_id = @houseId AND log_date >= DATE_SUB(NOW(), INTERVAL 30 DAY)";
                    
                    decimal monthlyConsumption = 0;
                    using (MySqlCommand cmd = new MySqlCommand(avgQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@houseId", houseId);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            monthlyConsumption = Convert.ToDecimal(result);
                        }
                    }

                    // Fallback if no logs
                    if (monthlyConsumption == 0)
                    {
                        monthlyConsumption = 150m; // Default monthly units
                    }

                    // Calculate prediction (add 10% buffer for seasonal variation)
                    decimal predictedUnits = monthlyConsumption * 1.1m;
                    decimal predictedAmount = Utils.TariffCalculator.CalculateBill(predictedUnits);

                    var prediction = new Prediction
                    {
                        UserId = userId,
                        HouseId = houseId,
                        PredictedMonth = DateTime.Now.AddMonths(1),
                        PredictedUnits = predictedUnits,
                        PredictedAmount = predictedAmount,
                        Confidence = 85m
                    };

                    // Save to DB
                    string saveQuery = @"INSERT INTO predictions (user_id, house_id, predicted_month, predicted_units, predicted_amount, confidence)
                                         VALUES (@userId, @houseId, @month, @units, @amount, @confidence)
                                         ON DUPLICATE KEY UPDATE
                                            predicted_units = @units, predicted_amount = @amount, confidence = @confidence";
                    using (MySqlCommand cmd = new MySqlCommand(saveQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@houseId", houseId);
                        cmd.Parameters.AddWithValue("@month", new DateTime(prediction.PredictedMonth.Year, prediction.PredictedMonth.Month, 1));
                        cmd.Parameters.AddWithValue("@units", prediction.PredictedUnits);
                        cmd.Parameters.AddWithValue("@amount", prediction.PredictedAmount);
                        cmd.Parameters.AddWithValue("@confidence", prediction.Confidence);
                        cmd.ExecuteNonQuery();
                    }

                    return prediction;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating prediction: {ex.Message}");
                return null;
            }
        }
    }
}