using System.Collections.Generic;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class EnergyService
    {
        private readonly EnergyRepository _energyRepository;

        public EnergyService()
        {
            _energyRepository = new EnergyRepository();
        }

        public List<UsageLog> GetDashboardData()
        {
            return _energyRepository.GetAllEnergyData();
        }
    }
}
