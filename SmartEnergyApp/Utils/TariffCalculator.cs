using System;

namespace SmartEnergyApp.Utils
{
    public static class TariffCalculator
    {
        public static decimal CalculateBill(decimal totalUnits)
        {
            decimal bill = 0;

            if (totalUnits <= 100)
            {
                bill = totalUnits * 5m;
            }
            else if (totalUnits <= 200)
            {
                // First 100 units = 500
                bill = 500m + ((totalUnits - 100m) * 10m);
            }
            else if (totalUnits <= 300)
            {
                // First 100 units = 500, Next 100 units = 1000. Total for 200 = 1500
                bill = 1500m + ((totalUnits - 200m) * 15m);
            }
            else
            {
                // First 100 units = 500, Next 100 = 1000, Next 100 = 1500. Total for 300 = 3000
                bill = 3000m + ((totalUnits - 300m) * 20m);
            }

            return bill;
        }
    }
}
