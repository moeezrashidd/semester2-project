using System;

namespace SmartEnergyApp.Models
{
    public class DailyLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int HouseId { get; set; }
        public int MeterId { get; set; }
        public DateTime LogDate { get; set; }
        public decimal KwhConsumed { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}