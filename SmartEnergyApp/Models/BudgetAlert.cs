using System;

namespace SmartEnergyApp.Models
{
    public class BudgetAlert
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int HouseId { get; set; }
        public decimal CumulativeCost { get; set; }
        public decimal BudgetThreshold { get; set; }
        public decimal PercentUsed { get; set; }
        public bool IsTriggered { get; set; }
        public DateTime TriggeredAt { get; set; }
    }
}