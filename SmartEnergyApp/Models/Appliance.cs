using System.Collections.Generic;

namespace SmartEnergyApp.Models
{
    public class Appliance
    {
        public int idappliances { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int PowerWatts { get; set; }
        public int applianceCategories_idapplianceCategories { get; set; }
        public int Houses_idHouses { get; set; }
        
        public ApplianceCategory Category { get; set; }
        public House House { get; set; }
        public List<UsageLog> UsageLogs { get; set; } = new List<UsageLog>();
    }
}
