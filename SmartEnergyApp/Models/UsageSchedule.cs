using System;

namespace SmartEnergyApp.Models
{
    public class UsageSchedule
    {
        public int Id { get; set; }
        public int ApplianceId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string DaysOfWeek { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}