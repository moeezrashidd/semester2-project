using System;

namespace SmartEnergyApp.Models
{
    public class UsageLog
    {
        public int Id { get; set; }
        public int ApplianceId { get; set; }
        public int UserId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal DurationMinutes { get; set; }
        public decimal EnergyConsumedKwh { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
