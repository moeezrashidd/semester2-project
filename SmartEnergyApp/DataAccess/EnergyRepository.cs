using System.Collections.Generic;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class EnergyRepository
    {
        private readonly DbConnection _db;

        public EnergyRepository()
        {
            _db = new DbConnection();
        }

        public List<EnergyData> GetAllEnergyData()
        {
            return new List<EnergyData>(); // TODO: Implement DB retrieval
        }
    }
}
