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

        public List<UsageLog> GetAllEnergyData()
        {
            return new List<UsageLog>(); // TODO: Implement DB retrieval
        }
    }
}
