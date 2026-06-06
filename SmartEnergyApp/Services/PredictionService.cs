using System;
using System.Net.Http;
using System.Collections.Generic;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;
using SmartEnergyApp.Config;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;

namespace SmartEnergyApp.Services
{
    public class PredictionService
    {
        private readonly PredictionRepository _repo;
        private readonly HttpClient _httpClient;

        public PredictionService()
        {
            _repo = new PredictionRepository();
            _httpClient = new HttpClient();
            var config = ApiConfig.Instance;
            if (!string.IsNullOrEmpty(config.PredictionApiBaseUrl))
                _httpClient.BaseAddress = new Uri(config.PredictionApiBaseUrl);
            if (!string.IsNullOrEmpty(config.ApiKey))
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ApiKey}");
        }

        public Prediction GetPredictionForUser(int userId)
        {
            // Attempt to fetch prediction from third‑party REST API first
            try
            {
                var response = _httpClient.GetAsync($"predictions?userId={userId}").Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var prediction = JsonConvert.DeserializeObject<Prediction>(json);
                    if (prediction != null)
                    {
                        // Persist fetched prediction locally
                        _repo.SavePrediction(prediction);
                        return prediction;
                    }
                }
            }
            catch (Exception)
            {
                // If API call fails, fall back to local data
            }

            // Check local repository for existing predictions
            List<Prediction> list = _repo.GetPredictionsByUserId(userId);
            
            // Return latest prediction if exists
            if (list.Count > 0)
            {
                return list[0];
            }

            // Fallback: Generate a simulation prediction
            try
            {
                int houseId = 0;
                decimal currentMonthUnits = 0;

                // Find user's house and current usage to build a smart simulation
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string getHouse = "SELECT idHouses FROM Houses WHERE User_idUser = @userId LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(getHouse, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            houseId = Convert.ToInt32(result);
                        }
                    }

                    if (houseId > 0)
                    {
                        string getUsage = @"
                            SELECT COALESCE(SUM(ul.energy_consumed_kwh), 0) 
                            FROM usage_logs ul
                            JOIN appliances a ON ul.appliance_id = a.id
                            WHERE a.user_id = (SELECT User_idUser FROM Houses WHERE idHouses = @houseId)
                              AND MONTH(ul.start_time) = MONTH(NOW()) AND YEAR(ul.start_time) = YEAR(NOW())";
                        using (MySqlCommand cmd = new MySqlCommand(getUsage, conn))
                        {
                            cmd.Parameters.AddWithValue("@houseId", houseId);
                            object result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                currentMonthUnits = Convert.ToDecimal(result);
                            }
                        }
                    }
                }

                if (houseId > 0)
                {
                    // Predict 15% increase for the next month
                    float predictedUnits = currentMonthUnits > 0 ? (float)currentMonthUnits * 1.15f : 150.0f;
                    decimal predictedBill = Utils.TariffCalculator.CalculateBill((decimal)predictedUnits);

                    Prediction prediction = new Prediction
                    {
                        Month = DateTime.Now.Month == 12 ? 1 : DateTime.Now.Month + 1,
                        Year = DateTime.Now.Month == 12 ? DateTime.Now.Year + 1 : DateTime.Now.Year,
                        PredictedUnits = predictedUnits,
                        predictedAmount = (float)predictedBill,
                        Houses_idHouses = houseId
                    };

                    _repo.SavePrediction(prediction);
                    return prediction;
                }
            }
            catch (Exception)
            {
                // Continue to static fallback
            }

            // Static fallback prediction
            return new Prediction
            {
                Month = DateTime.Now.Month == 12 ? 1 : DateTime.Now.Month + 1,
                Year = DateTime.Now.Month == 12 ? DateTime.Now.Year + 1 : DateTime.Now.Year,
                PredictedUnits = 180.5f,
                predictedAmount = (float)Utils.TariffCalculator.CalculateBill(180.5m),
                Houses_idHouses = 1
            };
        }
    }
}
