using System.Collections.Generic;

namespace SmartEnergyApp.Models
{
    public class TariffType
    {
        public int idTariffTypes { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        
        public List<TariffSlab> TariffSlabs { get; set; } = new List<TariffSlab>();
        public List<House> Houses { get; set; } = new List<House>();
    }
}
