namespace SmartEnergyApp.Models
{
    public class Prediction
    {
        public int idpredictions { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public float PredictedUnits { get; set; }
        public float predictedAmount { get; set; }
        public int Houses_idHouses { get; set; }
        
        public House House { get; set; }
    }
}
