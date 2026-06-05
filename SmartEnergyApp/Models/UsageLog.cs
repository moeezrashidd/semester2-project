using System;

namespace SmartEnergyApp.Models
{
    public class UsageLog
    {
        public int idUsageLogs { get; set; }
        public DateTime UsageDate { get; set; }
        public float HoursUsed { get; set; }
        public float UnitsConsumed { get; set; }
        public int appliances_idappliances { get; set; }
        
        public Appliance Appliance { get; set; }
    }
}
