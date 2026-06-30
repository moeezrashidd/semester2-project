using System;   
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

        public List<EnergyData> GetAllEnergyData()
        {
            try
            {
                return _energyRepository.GetAllEnergyData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAllEnergyData: {ex.Message}");
                return new List<EnergyData>();
            }
        }

        public List<EnergyData> GetUserEnergyData(int userId)
        {
            try
            {
                return _energyRepository.GetEnergyDataByUserId(userId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetUserEnergyData: {ex.Message}");
                return new List<EnergyData>();
            }
        }

        public decimal CalculateTotalConsumption(List<EnergyData> energyData)
        {
            decimal total = 0;
            foreach (var data in energyData)
            {
                total += data.ConsumptionKwh;
            }
            return total;
        }
    }
}
