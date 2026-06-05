using System.Collections.Generic;

namespace SmartEnergyApp.Models
{
    public class ApplianceCategory
    {
        public int idapplianceCategories { get; set; }
        public string categoryName { get; set; }
        
        public List<Appliance> Appliances { get; set; } = new List<Appliance>();
    }
}
