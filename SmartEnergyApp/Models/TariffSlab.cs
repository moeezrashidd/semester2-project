using System;

namespace SmartEnergyApp.Models
{
    public class TariffSlab
    {
        public int Id { get; set; }
        public string SlabName { get; set; }
        public decimal MinUnits { get; set; }
        public decimal? MaxUnits { get; set; }
        public decimal RatePerUnit { get; set; }
    }
}
