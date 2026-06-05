using System;

namespace SmartEnergyApp.Models
{
    public class Recommendation
    {
        public int idRecommendations { get; set; }
        public string message { get; set; }
        public string priority { get; set; }
        public DateTime DateCreated { get; set; }
        public int Houses_idHouses { get; set; }
        
        public House House { get; set; }
    }
}
