using System;
using System.Collections.Generic;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class RecommendationService
    {
        private readonly RecommendationRepository _recRepo;

        public RecommendationService()
        {
            _recRepo = new RecommendationRepository();
        }

        public List<Recommendation> GetUserRecommendations(int userId)
        {
            return _recRepo.GetByUserId(userId);
        }

        public List<Recommendation> GetHouseRecommendations(int houseId)
        {
            return _recRepo.GetByHouseId(houseId);
        }

        public List<Recommendation> GenerateAndSaveRecommendations(int userId, int houseId, decimal totalConsumption)
        {
            var generated = GenerateRecommendations(userId, houseId, totalConsumption);
            foreach (var rec in generated)
            {
                _recRepo.Insert(rec);
            }
            return _recRepo.GetByHouseId(houseId);
        }

        public List<Recommendation> GenerateRecommendations(int userId, int houseId, decimal totalConsumption)
        {
            var recommendations = new List<Recommendation>();
            try
            {
                // High consumption recommendation
                if (totalConsumption > 250)
                {
                    recommendations.Add(new Recommendation
                    {
                        UserId = userId,
                        HouseId = houseId,
                        RecommendationText = "Your energy consumption is high. Consider using appliances during off-peak hours (10 PM - 6 AM).",
                        PotentialSavings = totalConsumption * 2m,
                        Priority = "HIGH"
                    });
                }

                // AC efficiency
                recommendations.Add(new Recommendation
                {
                    UserId = userId,
                    HouseId = houseId,
                    RecommendationText = "Set AC temperature 2-3 degrees higher to save up to 15% on cooling costs.",
                    PotentialSavings = 200m,
                    Priority = "MEDIUM"
                });

                // LED bulbs
                recommendations.Add(new Recommendation
                {
                    UserId = userId,
                    HouseId = houseId,
                    RecommendationText = "Replace incandescent bulbs with LED bulbs to reduce lighting energy by 75%.",
                    PotentialSavings = 150m,
                    Priority = "MEDIUM"
                });

                // Appliance maintenance
                recommendations.Add(new Recommendation
                {
                    UserId = userId,
                    HouseId = houseId,
                    RecommendationText = "Service your AC and washing machine regularly to maintain efficiency.",
                    PotentialSavings = 250m,
                    Priority = "HIGH"
                });

                // Water heater
                recommendations.Add(new Recommendation
                {
                    UserId = userId,
                    HouseId = houseId,
                    RecommendationText = "Lower water heater temperature to 120°F (48°C) to save energy.",
                    PotentialSavings = 180m,
                    Priority = "LOW"
                });

                return recommendations;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating recommendations: {ex.Message}");
                return recommendations;
            }
        }

        public bool SaveRecommendation(Recommendation rec)
        {
            return _recRepo.Insert(rec) > 0;
        }

        public void MarkRecommendationAsImplemented(int recommendationId)
        {
            _recRepo.MarkImplemented(recommendationId);
        }

        public bool DeleteRecommendation(int recommendationId)
        {
            return _recRepo.Delete(recommendationId);
        }
    }
}