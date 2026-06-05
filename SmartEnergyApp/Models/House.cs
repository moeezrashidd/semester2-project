using System.Collections.Generic;

namespace SmartEnergyApp.Models
{
    public class House
    {
        public int idHouses { get; set; }
        public string HouseName { get; set; }
        public string MeterNumber { get; set; }
        public string address { get; set; }
        public int User_idUser { get; set; }
        public int TariffTypes_idTariffTypes { get; set; }
        
        public User User { get; set; }
        public TariffType TariffType { get; set; }
        public List<Appliance> Appliances { get; set; } = new List<Appliance>();
        public List<Bill> Bills { get; set; } = new List<Bill>();
        public List<Prediction> Predictions { get; set; } = new List<Prediction>();
        public List<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
    }
}
