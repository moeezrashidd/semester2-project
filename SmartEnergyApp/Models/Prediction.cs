using System;

namespace SmartEnergyApp.Models
{
    public class Prediction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int HouseId { get; set; }
        public DateTime PredictedMonth { get; set; }
        public decimal PredictedUnits { get; set; }
        public decimal PredictedAmount { get; set; }
        public decimal Confidence { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}