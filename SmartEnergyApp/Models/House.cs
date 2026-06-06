using System;

namespace SmartEnergyApp.Models
{
    public class House
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string MeterNumber { get; set; }
        public int? TariffTypeId { get; set; }
        public decimal MonthlyBudget { get; set; }
        public string SchedulerMode { get; set; } = "DAILY"; // "DAILY" or "MONTHLY"
        public DateTime CreatedAt { get; set; }
    }
}
