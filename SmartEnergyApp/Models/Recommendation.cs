using System;

namespace SmartEnergyApp.Models
{
    public class Recommendation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int HouseId { get; set; }
        public string RecommendationText { get; set; }
        public decimal PotentialSavings { get; set; }
        public string Priority { get; set; }
        public bool IsImplemented { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}