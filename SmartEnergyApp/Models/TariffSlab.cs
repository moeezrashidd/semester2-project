namespace SmartEnergyApp.Models
{
    public class TariffSlab
    {
        public int idTariffSlabs { get; set; }
        public int UnitFrom { get; set; }
        public decimal RatePerUnit { get; set; }
        public int? UnitTo { get; set; }
        public int TariffTypes_idTariffTypes { get; set; }
        
        public TariffType TariffType { get; set; }
    }
}
