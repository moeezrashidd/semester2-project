using System;

namespace SmartEnergyApp.Models
{
    public class EnergyData
    {
        public int Id { get; set; }
        public decimal ConsumptionKwh { get; set; }
        public DateTime RecordDate { get; set; }
        public int UserId { get; set; }
    }
}
