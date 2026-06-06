using System;
using System.IO;
using Newtonsoft.Json;

namespace SmartEnergyApp.Config
{
    public class ApiConfig
    {
        public string PredictionApiBaseUrl { get; set; }
        public string RecommendationApiBaseUrl { get; set; }
        public string ApiKey { get; set; }

        private static readonly Lazy<ApiConfig> _instance = new Lazy<ApiConfig>(LoadConfig);
        public static ApiConfig Instance => _instance.Value;

        private static ApiConfig LoadConfig()
        {
            var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (!File.Exists(configPath))
            {
                // Return default empty config if file missing
                return new ApiConfig();
            }
            var json = File.ReadAllText(configPath);
            return JsonConvert.DeserializeObject<ApiConfig>(json) ?? new ApiConfig();
        }
    }
}
