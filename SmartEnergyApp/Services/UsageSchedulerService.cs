using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class UsageSchedulerService
    {
        private readonly BillingRepository _billingRepo;
        private Timer _dailyTimer;
        private Timer _applianceSchedulerTimer;
        private bool _isRunning;

        public event Action<int, decimal, decimal> OnBudgetWarningTriggered;

        public UsageSchedulerService()
        {
            _billingRepo = new BillingRepository();
        }

        public void Start()
        {
            ScheduleNextRun();
            StartApplianceSchedulerTimer();
        }

        public void Stop()
        {
            _dailyTimer?.Dispose();
            _applianceSchedulerTimer?.Dispose();
        }

        private void ScheduleNextRun()
        {
            var now = DateTime.Now;
            var targetTime = new DateTime(now.Year, now.Month, now.Day, 23, 59, 0);
            if (now > targetTime)
            {
                targetTime = targetTime.AddDays(1);
            }

            var delay = targetTime - now;
            _dailyTimer = new Timer(async _ =>
            {
                await RunDailyScheduledTask();
            }, null, (int)delay.TotalMilliseconds, Timeout.Infinite);
        }

        /// <summary>
        /// Runs every 1 minute. For each scheduler-enabled appliance,
        /// checks if its interval has elapsed and logs usage + recalculates billing.
        /// </summary>
        private void StartApplianceSchedulerTimer()
        {
            // Check every 60 seconds
            _applianceSchedulerTimer = new Timer(async _ =>
            {
                await RunPerApplianceScheduledUsage();
            }, null, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));
        }

        public async Task RunDailyScheduledTask()
        {
            if (_isRunning) return;
            _isRunning = true;

            try
            {
                await ProcessAllActiveSchedules();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in scheduled task: {ex.Message}");
            }
            finally
            {
                _isRunning = false;
                ScheduleNextRun();
            }
        }

        public async Task RunHourlyBillingRecalculation()
        {
            try
            {
                var houses = _billingRepo.GetAllHouses();
                foreach (var house in houses)
                {
                    decimal schedulerKwh = _billingRepo.GetCurrentMonthCumulativeKwh(house.Id);
                    decimal manualKwh = _billingRepo.GetCurrentMonthManualCumulativeKwh(house.Id);
                    decimal totalKwh = schedulerKwh + manualKwh;

                    decimal estimatedCost = SmartEnergyApp.Utils.TariffCalculator.CalculateBill(totalKwh);

                    // Update monthly summary
                    _billingRepo.UpdateMonthlySummary(house.UserId, house.Id, totalKwh, estimatedCost);

                    // Check budget threshold
                    CheckBudgetThreshold(house, estimatedCost, house.MonthlyBudget);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in hourly billing recalculation: {ex.Message}");
            }
        }

        // ── Per-Appliance Automatic Usage Logging ──
        private Dictionary<int, DateTime> _lastRunTimes = new Dictionary<int, DateTime>();

        /// <summary>
        /// For each appliance with scheduler_enabled=1, if the configured interval
        /// (scheduler_interval_minutes) has elapsed since the last run, auto-log usage
        /// based on wattage * (interval/60) and recalculate billing for that house.
        /// </summary>
        public async Task RunPerApplianceScheduledUsage()
        {
            try
            {
                var appliances = _billingRepo.GetSchedulerEnabledAppliances();
                var now = DateTime.Now;

                foreach (var appliance in appliances)
                {
                    // Check if interval has elapsed since last run for this appliance
                    if (_lastRunTimes.ContainsKey(appliance.Id))
                    {
                        var elapsed = (now - _lastRunTimes[appliance.Id]).TotalMinutes;
                        if (elapsed < appliance.SchedulerIntervalMinutes)
                            continue;
                    }

                    // Calculate kWh for one interval: wattage * (interval_minutes / 60) / 1000
                    decimal hoursInInterval = (decimal)appliance.SchedulerIntervalMinutes / 60m;
                    decimal kwhConsumed = (appliance.PowerRatingWatts * hoursInInterval) / 1000m;

                    if (kwhConsumed <= 0) continue;

                    // Get house info for this appliance
                    var house = _billingRepo.GetHouseById(appliance.HouseId);
                    if (house == null) continue;

                    // Log usage for this appliance
                    var meter = _billingRepo.GetMeterByHouseId(house.Id);
                    var cumulativeKwh = _billingRepo.GetCurrentMonthCumulativeKwh(house.Id);
                    var slab = _billingRepo.GetMatchingTariffSlab(cumulativeKwh + kwhConsumed);
                    decimal rate = slab?.RatePerUnit ?? 0;
                    decimal cost = kwhConsumed * rate;

                    var dailyLog = new DailyLog
                    {
                        UserId = house.UserId,
                        HouseId = house.Id,
                        MeterId = meter?.Id ?? 0,
                        KwhConsumed = kwhConsumed,
                        LogDate = now.Date,
                        TotalCost = cost
                    };
                    _billingRepo.InsertDailyLog(dailyLog);

                    // Recalculate monthly summary for this house
                    decimal schedulerKwh = _billingRepo.GetCurrentMonthCumulativeKwh(house.Id);
                    decimal manualKwh = _billingRepo.GetCurrentMonthManualCumulativeKwh(house.Id);
                    decimal totalKwh = schedulerKwh + manualKwh;

                    decimal estimatedCost = SmartEnergyApp.Utils.TariffCalculator.CalculateBill(totalKwh);
                    _billingRepo.UpdateMonthlySummary(house.UserId, house.Id, totalKwh, estimatedCost);

                    // Check budget
                    CheckBudgetThreshold(house, estimatedCost, house.MonthlyBudget);

                    // Update last-run time
                    _lastRunTimes[appliance.Id] = now;

                    Console.WriteLine($"[SCHEDULER] Auto-logged {kwhConsumed:F4} kWh for '{appliance.Name}' (interval: {appliance.SchedulerIntervalMinutes} min)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in per-appliance scheduler: {ex.Message}");
            }
        }

        public async Task ProcessAllActiveSchedules(bool forceDaily = false, bool forceMonthly = false)
        {
            var now = DateTime.Now;
            var isFirstOfMonth = now.Day == 1;

            var schedules = _billingRepo.GetActiveSchedules();
            var schedulesByHouse = new Dictionary<int, List<UsageSchedule>>();

            foreach (var schedule in schedules)
            {
                var appliance = _billingRepo.GetApplianceById(schedule.ApplianceId);
                if (appliance == null || !appliance.IsActive) continue;

                if (!schedulesByHouse.ContainsKey(appliance.HouseId))
                {
                    schedulesByHouse[appliance.HouseId] = new List<UsageSchedule>();
                }
                schedulesByHouse[appliance.HouseId].Add(schedule);
            }

            foreach (var houseId in schedulesByHouse.Keys)
            {
                var house = _billingRepo.GetHouseById(houseId);
                if (house == null) continue;

                bool runDaily = forceDaily || (house.SchedulerMode == "DAILY");
                bool runMonthly = forceMonthly || (house.SchedulerMode == "MONTHLY" && isFirstOfMonth);

                if (runDaily)
                {
                    decimal dailyKwh = 0;
                    var dayOfWeek = now.DayOfWeek.ToString().ToUpper();

                    foreach (var schedule in schedulesByHouse[houseId])
                    {
                        if (schedule.DaysOfWeek.Contains(dayOfWeek))
                        {
                            var appliance = _billingRepo.GetApplianceById(schedule.ApplianceId);
                            if (appliance != null)
                            {
                                dailyKwh += CalculateDailyKwh(appliance.Wattage, appliance.AvgDailyHours);
                            }
                        }
                    }

                    if (dailyKwh > 0)
                    {
                        await ProcessHouseLog(house, dailyKwh, now.Date);
                    }
                }
                else if (runMonthly)
                {
                    decimal monthlyKwh = 0;
                    var targetMonth = now.AddMonths(-1);
                    int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);

                    for (int d = 1; d <= daysInMonth; d++)
                    {
                        var loopDate = new DateTime(targetMonth.Year, targetMonth.Month, d);
                        var loopDayOfWeek = loopDate.DayOfWeek.ToString().ToUpper();

                        foreach (var schedule in schedulesByHouse[houseId])
                        {
                            if (schedule.DaysOfWeek.Contains(loopDayOfWeek))
                            {
                                var appliance = _billingRepo.GetApplianceById(schedule.ApplianceId);
                                if (appliance != null)
                                {
                                    monthlyKwh += CalculateDailyKwh(appliance.Wattage, appliance.AvgDailyHours);
                                }
                            }
                        }
                    }

                    if (monthlyKwh > 0)
                    {
                        await ProcessHouseLog(house, monthlyKwh, now.Date);
                    }
                }
            }
        }

        public decimal CalculateDailyKwh(decimal wattage, decimal avgDailyHours)
        {
            return (wattage * avgDailyHours) / 1000;
        }

        private async Task ProcessHouseLog(House house, decimal kwhConsumed, DateTime logDate)
        {
            try
            {
                int houseId = house.Id;
                var meter = _billingRepo.GetMeterByHouseId(houseId);
                int meterId = meter?.Id ?? 0;

                var cumulativeKwh = _billingRepo.GetCurrentMonthCumulativeKwh(houseId);
                var tariffSlab = _billingRepo.GetMatchingTariffSlab(cumulativeKwh + kwhConsumed);

                decimal rate = tariffSlab?.RatePerUnit ?? 0;
                decimal cost = kwhConsumed * rate;

                var dailyLog = new DailyLog
                {
                    UserId = house.UserId,
                    HouseId = houseId,
                    MeterId = meterId,
                    KwhConsumed = kwhConsumed,
                    LogDate = logDate,
                    TotalCost = cost
                };

                _billingRepo.InsertDailyLog(dailyLog);

                // Recalculate monthly summary for this house
                _billingRepo.RecalculateHouseMonthlySummary(house.UserId, houseId);

                var newCumulativeCost = _billingRepo.GetCurrentMonthCumulativeCost(houseId);
                CheckBudgetThreshold(house, newCumulativeCost, house.MonthlyBudget);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing house daily log: {ex.Message}");
            }
        }

        private void CheckBudgetThreshold(House house, decimal cumulativeCost, decimal monthlyBudget)
        {
            if (monthlyBudget <= 0 || house == null) return;

            decimal percentUsed = (cumulativeCost / monthlyBudget) * 100;

            if (percentUsed >= 80)
            {
                var alert = new BudgetAlert
                {
                    UserId = house.UserId,
                    HouseId = house.Id,
                    CumulativeCost = cumulativeCost,
                    BudgetThreshold = monthlyBudget,
                    PercentUsed = percentUsed,
                    IsTriggered = true,
                    TriggeredAt = DateTime.Now
                };

                _billingRepo.InsertBudgetAlert(alert);
                LogBudgetWarning(house.Id, cumulativeCost, percentUsed);
            }
        }

        public void LogBudgetWarning(int houseId, decimal cumulativeCost, decimal percentUsed)
        {
            OnBudgetWarningTriggered?.Invoke(houseId, cumulativeCost, percentUsed);
            Console.WriteLine($"[BUDGET WARNING] House {houseId}: Cumulative cost ${cumulativeCost:F2} " +
                            $"({percentUsed:F1}% of budget) exceeded 80% threshold");
        }
    }
}
