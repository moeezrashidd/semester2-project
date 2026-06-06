using System;
using System.Collections.Generic;
using System.Net.Http;
using SmartEnergyApp.Config;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

namespace SmartEnergyApp.Services
{
    public class RecommendationService
    {
        private readonly RecommendationRepository _repo;
        private readonly HttpClient _httpClient;

        public RecommendationService()
        {
            _repo = new RecommendationRepository();
            _httpClient = new HttpClient();
            var config = ApiConfig.Instance;
            if (!string.IsNullOrEmpty(config.RecommendationApiBaseUrl))
                _httpClient.BaseAddress = new Uri(config.RecommendationApiBaseUrl);
            if (!string.IsNullOrEmpty(config.ApiKey))
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ApiKey}");
        }

        public List<Recommendation> GetRecommendationsForUser(int userId)
        {
            // Try to fetch recommendations from third‑party API first
            try
            {
                var response = _httpClient.GetAsync($"recommendations?userId={userId}").Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var apiRecs = JsonConvert.DeserializeObject<List<Recommendation>>(json);
                    if (apiRecs != null && apiRecs.Count > 0)
                    {
                        // Persist fetched recommendations locally
                        foreach (var rec in apiRecs) _repo.SaveRecommendation(rec);
                        return apiRecs;
                    }
                }
            }
            catch (Exception)
            {
                // API call failed, fall back to local data
            }

            // Check local repository for existing recommendations
            List<Recommendation> list = _repo.GetRecommendationsByUserId(userId);
            if (list.Count > 0)
            {
                return list;
            }

            // Fallback: Generate rule‑based recommendations
            try
            {
                int houseId = 0;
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
                        var rec1 = new Recommendation
                        {
                            message = "Limit high-power appliances (e.g. AC, Heater) during peak load hours (6 PM - 10 PM).",
                            priority = "High",
                            DateCreated = DateTime.Now,
                            Houses_idHouses = houseId
                        };
                        var rec2 = new Recommendation
                        {
                            message = "Unplug unused electronics to reduce stand‑by power draw (vampire load).",
                            priority = "Medium",
                            DateCreated = DateTime.Now,
                            Houses_idHouses = houseId
                        };
                        var rec3 = new Recommendation
                        {
                            message = "Consider replacing incandescent bulbs with LED bulbs to save up to 80% lighting energy.",
                            priority = "Low",
                            DateCreated = DateTime.Now,
                            Houses_idHouses = houseId
                        };

                        _repo.SaveRecommendation(rec1);
                        _repo.SaveRecommendation(rec2);
                        _repo.SaveRecommendation(rec3);

                        list.Add(rec1);
                        list.Add(rec2);
                        list.Add(rec3);
                    }
                }
            }
            catch (Exception)
            {
                // Suppress or handle
            }

            if (list.Count == 0)
            {
                list.Add(new Recommendation { message = "Limit usage of high wattage appliances during peak hours.", priority = "High" });
                list.Add(new Recommendation { message = "Switch to LED lights to conserve power.", priority = "Medium" });
            }

            return list;
        }
    }
}
