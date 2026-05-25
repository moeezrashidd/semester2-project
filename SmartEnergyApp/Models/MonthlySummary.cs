using System;

namespace SmartEnergyApp.Models
{
    public class MonthlySummary
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime BillingMonth { get; set; }
        public decimal TotalEnergyKwh { get; set; }
        public decimal EstimatedCost { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
