using System;
using System.Collections.Generic;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class BillingService
    {
        private readonly BillingRepository _billingRepo;

        public BillingService()
        {
            _billingRepo = new BillingRepository();
        }

        public int CreateHouse(int userId, string name, string address, decimal monthlyBudget)
        {
            var house = new House
            {
                UserId = userId,
                Name = name,
                Address = address,
                MonthlyBudget = monthlyBudget,
                CreatedAt = DateTime.Now
            };
            return _billingRepo.CreateHouse(house);
        }

        public House GetHouse(int houseId)
        {
            return _billingRepo.GetHouseById(houseId);
        }

        public int CreateAppliance(int houseId, string name, decimal wattage, decimal avgDailyHours, bool isActive = true)
        {
            var appliance = new Appliance
            {
                HouseId = houseId,
                Name = name,
                Wattage = wattage,
                AvgDailyHours = avgDailyHours,
                IsActive = isActive,
                CreatedAt = DateTime.Now
            };
            return _billingRepo.CreateAppliance(appliance);
        }

        public int CreateMeter(int houseId, string meterSerial, decimal currentReading)
        {
            var meter = new Meter
            {
                HouseId = houseId,
                MeterSerial = meterSerial,
                CurrentReading = currentReading,
                CreatedAt = DateTime.Now
            };
            return _billingRepo.CreateMeter(meter);
        }

        public int CreateSchedule(int applianceId, TimeSpan startTime, TimeSpan endTime, string daysOfWeek, bool isActive = true)
        {
            var schedule = new UsageSchedule
            {
                ApplianceId = applianceId,
                StartTime = startTime,
                EndTime = endTime,
                DaysOfWeek = daysOfWeek,
                IsActive = isActive,
                CreatedAt = DateTime.Now
            };
            return _billingRepo.CreateSchedule(schedule);
        }

        public BillingSummary GetBillingSummary(int houseId)
        {
            var house = _billingRepo.GetHouseById(houseId);
            if (house == null) return null;

            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var dailyLogs = _billingRepo.GetDailyLogsByHouseId(houseId, startOfMonth, endOfMonth);

            decimal totalKwh = 0;
            decimal totalCost = 0;
            foreach (var log in dailyLogs)
            {
                totalKwh += log.KwhConsumed;
                totalCost += log.TotalCost;
            }

            var tariffSlab = _billingRepo.GetMatchingTariffSlab(totalKwh);

            decimal percentUsed = 0;
            bool budgetWarning = false;
            if (house.MonthlyBudget > 0)
            {
                percentUsed = (totalCost / house.MonthlyBudget) * 100;
                budgetWarning = percentUsed >= 80;
            }

            return new BillingSummary
            {
                HouseId = houseId,
                HouseName = house.Name,
                BillingMonth = DateTime.Now.Month,
                BillingYear = DateTime.Now.Year,
                TotalKwh = totalKwh,
                ActiveTariffSlabName = tariffSlab?.SlabName ?? "N/A",
                TotalCost = totalCost,
                BudgetWarning = budgetWarning,
                BudgetPercentUsed = percentUsed
            };
        }
    }

    public class BillingSummary
    {
        public int HouseId { get; set; }
        public string HouseName { get; set; }
        public int BillingMonth { get; set; }
        public int BillingYear { get; set; }
        public decimal TotalKwh { get; set; }
        public string ActiveTariffSlabName { get; set; }
        public decimal TotalCost { get; set; }
        public bool BudgetWarning { get; set; }
        public decimal BudgetPercentUsed { get; set; }
    }
}
