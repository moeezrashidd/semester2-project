using System;
using System.Collections.Generic;
using System.Data;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class HouseService
    {
        private readonly HouseRepository _houseRepo;

        public HouseService()
        {
            _houseRepo = new HouseRepository();
        }

        public List<House> GetUserHouses(int userId)
        {
            return _houseRepo.GetHousesByUserId(userId);
        }

        public DataTable GetUserHousesAsDataTable(int userId)
        {
            return _houseRepo.GetHousesAsDataTable(userId);
        }

        public bool AddHouse(int userId, string houseName, string address, decimal monthlyBudget)
        {
            var house = new House
            {
                UserId = userId,
                Name = houseName,
                Address = address,
                MonthlyBudget = monthlyBudget,
                SchedulerMode = "DAILY"
            };
            return _houseRepo.CreateHouse(house) > 0;
        }

        public bool AddHouse(House house)
        {
            return _houseRepo.CreateHouse(house) > 0;
        }

        public bool UpdateHouse(int houseId, string houseName, string address, decimal monthlyBudget)
        {
            var house = _houseRepo.GetHouseById(houseId);
            if (house == null) return false;
            house.Name = houseName;
            house.Address = address;
            house.MonthlyBudget = monthlyBudget;
            return _houseRepo.UpdateHouse(house);
        }

        public bool UpdateHouse(House house)
        {
            return _houseRepo.UpdateHouse(house);
        }

        public bool DeleteHouse(int houseId)
        {
            return _houseRepo.DeleteHouse(houseId);
        }

        public bool UpdateSchedulerMode(int houseId, string mode)
        {
            return _houseRepo.UpdateSchedulerMode(houseId, mode);
        }

        public House GetHouseById(int houseId)
        {
            return _houseRepo.GetHouseById(houseId);
        }
    }
}