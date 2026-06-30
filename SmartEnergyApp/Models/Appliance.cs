llllllllllusing System;

namespace SmartEnergyApp.Models
{
    public class Appliance
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int HouseId { get; set; }
        public int? CategoryId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal PowerRatingWatts { get; set; }
        public decimal Wattage
        {
            get { return PowerRatingWatts; }
            set { PowerRatingWatts = value; }
        }
        public decimal AvgDailyHours { get; set; }
        public bool IsActive { get; set; }
        public bool SchedulerEnabled { get; set; }
        public int SchedulerIntervalMinutes { get; set; } = 60;
        public DateTime CreatedAt { get; set; }
    }
}
