using System;

namespace SmartEnergyApp.Models
{
    public class Meter
    {
        public int Id { get; set; }
        public int HouseId { get; set; }
        public string MeterSerial { get; set; }
        public decimal CurrentReading { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
