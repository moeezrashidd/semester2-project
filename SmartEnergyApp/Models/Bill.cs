namespace SmartEnergyApp.Models
{
    public class Bill
    {
        public int idBills { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public float TotalUnits { get; set; }
        public float Amount { get; set; }
        public int Houses_idHouses { get; set; }
        
        public House House { get; set; }
    }
}
