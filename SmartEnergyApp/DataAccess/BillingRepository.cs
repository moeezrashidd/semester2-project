using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class BillingRepository
    {
        private readonly DbConnection _db;

        public BillingRepository()
        {
            _db = new DbConnection();
        }

        // ── House ──

        public int CreateHouse(House house)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO houses (user_id, house_name, meter_number, address, tariff_type_id, monthly_budget, scheduler_mode)
                                 VALUES (@userId, @name, @meter, @address, @tariffTypeId, @budget, @schedulerMode);
                                 SELECT LAST_INSERT_ID();";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", house.UserId);
                    cmd.Parameters.AddWithValue("@name", house.Name);
                    cmd.Parameters.AddWithValue("@meter", (object)house.MeterNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", (object)house.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tariffTypeId", house.TariffTypeId.HasValue ? (object)house.TariffTypeId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@budget", house.MonthlyBudget);
                    cmd.Parameters.AddWithValue("@schedulerMode", house.SchedulerMode ?? "DAILY");
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public House GetHouseById(int houseId)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_name, meter_number, address, 
                                        tariff_type_id, monthly_budget, scheduler_mode, created_at
                                 FROM houses WHERE id = @houseId";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new House
                            {
                                Id = reader.GetInt32("id"),
                                UserId = reader.GetInt32("user_id"),
                                Name = reader.GetString("house_name"),
                                MeterNumber = reader.IsDBNull(reader.GetOrdinal("meter_number")) ? null : reader.GetString("meter_number"),
                                Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
                                TariffTypeId = reader.IsDBNull(reader.GetOrdinal("tariff_type_id")) ? (int?)null : reader.GetInt32("tariff_type_id"),
                                MonthlyBudget = reader.GetDecimal("monthly_budget"),
                                SchedulerMode = reader.GetString("scheduler_mode"),
                                CreatedAt = reader.GetDateTime("created_at")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<House> GetHousesByUserId(int userId)
        {
            var houses = new List<House>();
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_name, meter_number, address, 
                                        tariff_type_id, monthly_budget, scheduler_mode, created_at
                                 FROM houses WHERE user_id = @userId ORDER BY created_at DESC";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            houses.Add(new House
                            {
                                Id = reader.GetInt32("id"),
                                UserId = reader.GetInt32("user_id"),
                                Name = reader.GetString("house_name"),
                                MeterNumber = reader.IsDBNull(reader.GetOrdinal("meter_number")) ? null : reader.GetString("meter_number"),
                                Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
                                TariffTypeId = reader.IsDBNull(reader.GetOrdinal("tariff_type_id")) ? (int?)null : reader.GetInt32("tariff_type_id"),
                                MonthlyBudget = reader.GetDecimal("monthly_budget"),
                                SchedulerMode = reader.GetString("scheduler_mode"),
                                CreatedAt = reader.GetDateTime("created_at")
                            });
                        }
                    }
                }
            }
            return houses;
        }

        public List<House> GetAllHouses()
        {
            var houses = new List<House>();
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_name, meter_number, address, 
                                        tariff_type_id, monthly_budget, scheduler_mode, created_at
                                 FROM houses ORDER BY created_at DESC";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            houses.Add(new House
                            {
                                Id = reader.GetInt32("id"),
                                UserId = reader.GetInt32("user_id"),
                                Name = reader.GetString("house_name"),
                                MeterNumber = reader.IsDBNull(reader.GetOrdinal("meter_number")) ? null : reader.GetString("meter_number"),
                                Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
                                TariffTypeId = reader.IsDBNull(reader.GetOrdinal("tariff_type_id")) ? (int?)null : reader.GetInt32("tariff_type_id"),
                                MonthlyBudget = reader.GetDecimal("monthly_budget"),
                                SchedulerMode = reader.GetString("scheduler_mode"),
                                CreatedAt = reader.GetDateTime("created_at")
                            });
                        }
                    }
                }
            }
            return houses;
        }

        // ── Appliance ──

        public int CreateAppliance(Appliance appliance)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO appliances (user_id, house_id, category_id, name, type, power_rating_watts, avg_daily_hours, is_active, scheduler_enabled, scheduler_interval_minutes)
                                 VALUES (@userId, @houseId, @categoryId, @name, @type, @wattage, @avgHours, @isActive, @schedulerEnabled, @intervalMin);
                                 SELECT LAST_INSERT_ID();";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", appliance.UserId);
                    cmd.Parameters.AddWithValue("@houseId", appliance.HouseId);
                    cmd.Parameters.AddWithValue("@categoryId", appliance.CategoryId.HasValue ? (object)appliance.CategoryId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@name", appliance.Name);
                    cmd.Parameters.AddWithValue("@type", appliance.Type);
                    cmd.Parameters.AddWithValue("@wattage", appliance.PowerRatingWatts);
                    cmd.Parameters.AddWithValue("@avgHours", appliance.AvgDailyHours);
                    cmd.Parameters.AddWithValue("@isActive", appliance.IsActive);
                    cmd.Parameters.AddWithValue("@schedulerEnabled", appliance.SchedulerEnabled);
                    cmd.Parameters.AddWithValue("@intervalMin", appliance.SchedulerIntervalMinutes);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public Appliance GetApplianceById(int applianceId)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_id, category_id, name, type, 
                                         power_rating_watts, avg_daily_hours, is_active, 
                                         scheduler_enabled, scheduler_interval_minutes, created_at
                                  FROM appliances WHERE id = @applianceId";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@applianceId", applianceId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapAppliance(reader);
                        }
                    }
                }
            }
            return null;
        }

        public List<Appliance> GetAppliancesByHouseId(int houseId)
        {
            var appliances = new List<Appliance>();
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_id, category_id, name, type, 
                                         power_rating_watts, avg_daily_hours, is_active, 
                                         scheduler_enabled, scheduler_interval_minutes, created_at
                                  FROM appliances WHERE house_id = @houseId AND is_active = 1";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appliances.Add(MapAppliance(reader));
                        }
                    }
                }
            }
            return appliances;
        }

        // ── Meter ──

        public int CreateMeter(Meter meter)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO meters (house_id, meter_serial, current_reading)
                                 VALUES (@houseId, @serial, @reading);
                                 SELECT LAST_INSERT_ID();";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", meter.HouseId);
                    cmd.Parameters.AddWithValue("@serial", meter.MeterSerial);
                    cmd.Parameters.AddWithValue("@reading", meter.CurrentReading);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public Meter GetMeterByHouseId(int houseId)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, house_id, meter_serial, current_reading, created_at
                                 FROM meters WHERE house_id = @houseId LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Meter
                            {
                                Id = reader.GetInt32("id"),
                                HouseId = reader.GetInt32("house_id"),
                                MeterSerial = reader.GetString("meter_serial"),
                                CurrentReading = reader.GetDecimal("current_reading"),
                                CreatedAt = reader.GetDateTime("created_at")
                            };
                        }
                    }
                }
            }
            return null;
        }

        // ── Schedule ──

        public int CreateSchedule(UsageSchedule schedule)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO usage_schedules (appliance_id, start_time, end_time, days_of_week, is_active)
                                 VALUES (@applianceId, @startTime, @endTime, @days, @isActive);
                                 SELECT LAST_INSERT_ID();";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@applianceId", schedule.ApplianceId);
                    cmd.Parameters.AddWithValue("@startTime", schedule.StartTime.ToString(@"hh\:mm"));
                    cmd.Parameters.AddWithValue("@endTime", schedule.EndTime.ToString(@"hh\:mm"));
                    cmd.Parameters.AddWithValue("@days", schedule.DaysOfWeek);
                    cmd.Parameters.AddWithValue("@isActive", schedule.IsActive);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<UsageSchedule> GetActiveSchedules()
        {
            var schedules = new List<UsageSchedule>();
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT us.id, us.appliance_id, us.start_time, us.end_time,
                                        us.days_of_week, us.is_active, us.created_at
                                 FROM usage_schedules us
                                 JOIN appliances a ON us.appliance_id = a.id
                                 WHERE us.is_active = 1 AND a.is_active = 1";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            schedules.Add(new UsageSchedule
                            {
                                Id = reader.GetInt32("id"),
                                ApplianceId = reader.GetInt32("appliance_id"),
                                StartTime = TimeSpan.Parse(reader.GetString("start_time")),
                                EndTime = TimeSpan.Parse(reader.GetString("end_time")),
                                DaysOfWeek = reader.GetString("days_of_week"),
                                IsActive = reader.GetBoolean("is_active"),
                                CreatedAt = reader.GetDateTime("created_at")
                            });
                        }
                    }
                }
            }
            return schedules;
        }

        // ── Daily Logs ──

        public int InsertDailyLog(DailyLog log)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO daily_logs (user_id, house_id, meter_id, kwh_consumed, log_date, total_cost)
                                 VALUES (@userId, @houseId, @meterId, @kwh, @logDate, @cost);
                                 SELECT LAST_INSERT_ID();";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", log.UserId > 0 ? (object)log.UserId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@houseId", log.HouseId);
                    cmd.Parameters.AddWithValue("@meterId", log.MeterId > 0 ? (object)log.MeterId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@kwh", log.KwhConsumed);
                    cmd.Parameters.AddWithValue("@logDate", log.LogDate);
                    cmd.Parameters.AddWithValue("@cost", log.TotalCost);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public decimal GetCurrentMonthCumulativeKwh(int houseId)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                string query = @"SELECT COALESCE(SUM(kwh_consumed), 0) FROM daily_logs
                                 WHERE house_id = @houseId AND log_date >= @startOfMonth";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    cmd.Parameters.AddWithValue("@startOfMonth", startOfMonth);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        public decimal GetCurrentMonthCumulativeCost(int houseId)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                string query = @"SELECT COALESCE(SUM(total_cost), 0) FROM daily_logs
                                 WHERE house_id = @houseId AND log_date >= @startOfMonth";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    cmd.Parameters.AddWithValue("@startOfMonth", startOfMonth);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        public TariffSlab GetMatchingTariffSlab(decimal cumulativeKwh)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, slab_name, min_units, max_units, rate_per_unit
                                 FROM tariff_slabs
                                 WHERE min_units <= @kwh AND (max_units IS NULL OR max_units >= @kwh)
                                 ORDER BY min_units DESC LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kwh", cumulativeKwh);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TariffSlab
                            {
                                Id = reader.GetInt32("id"),
                                SlabName = reader.GetString("slab_name"),
                                MinUnits = reader.GetDecimal("min_units"),
                                MaxUnits = reader.IsDBNull(reader.GetOrdinal("max_units")) ? (decimal?)null : reader.GetDecimal("max_units"),
                                RatePerUnit = reader.GetDecimal("rate_per_unit")
                            };
                        }
                    }
                }

                // Fallback to highest slab
                conn.Close();
                conn.Open();
                string fallbackQuery = @"SELECT id, slab_name, min_units, max_units, rate_per_unit
                                         FROM tariff_slabs ORDER BY min_units DESC LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(fallbackQuery, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TariffSlab
                            {
                                Id = reader.GetInt32("id"),
                                SlabName = reader.GetString("slab_name"),
                                MinUnits = reader.GetDecimal("min_units"),
                                MaxUnits = reader.IsDBNull(reader.GetOrdinal("max_units")) ? (decimal?)null : reader.GetDecimal("max_units"),
                                RatePerUnit = reader.GetDecimal("rate_per_unit")
                            };
                        }
                    }
                }
            }
            return null;
        }

        // ── Budget Alerts ──

        public void InsertBudgetAlert(BudgetAlert alert)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO budget_alerts (user_id, house_id, cumulative_cost, budget_threshold, percent_used, is_triggered, triggered_at)
                                 VALUES (@userId, @houseId, @cumulativeCost, @threshold, @percent, @isTriggered, @triggeredAt)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", alert.UserId > 0 ? (object)alert.UserId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@houseId", alert.HouseId);
                    cmd.Parameters.AddWithValue("@cumulativeCost", alert.CumulativeCost);
                    cmd.Parameters.AddWithValue("@threshold", alert.BudgetThreshold);
                    cmd.Parameters.AddWithValue("@percent", alert.PercentUsed);
                    cmd.Parameters.AddWithValue("@isTriggered", alert.IsTriggered);
                    cmd.Parameters.AddWithValue("@triggeredAt", alert.TriggeredAt);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<DailyLog> GetDailyLogsByHouseId(int houseId, DateTime startDate, DateTime endDate)
        {
            var logs = new List<DailyLog>();
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_id, meter_id, kwh_consumed, log_date, total_cost, created_at
                                 FROM daily_logs
                                 WHERE house_id = @houseId AND log_date >= @startDate AND log_date <= @endDate
                                 ORDER BY log_date";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logs.Add(new DailyLog
                            {
                                Id = reader.GetInt32("id"),
                                UserId = reader.IsDBNull(reader.GetOrdinal("user_id")) ? 0 : reader.GetInt32("user_id"),
                                HouseId = reader.GetInt32("house_id"),
                                MeterId = reader.IsDBNull(reader.GetOrdinal("meter_id")) ? 0 : reader.GetInt32("meter_id"),
                                KwhConsumed = reader.GetDecimal("kwh_consumed"),
                                LogDate = reader.GetDateTime("log_date"),
                                TotalCost = reader.GetDecimal("total_cost"),
                                CreatedAt = reader.GetDateTime("created_at")
                            });
                        }
                    }
                }
            }
            return logs;
        }

        // ── Monthly Summary ──

        public void UpdateMonthlySummary(int userId, int houseId, decimal totalKwh, decimal estimatedCost)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                var billingMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                string query = @"INSERT INTO monthly_summary (user_id, house_id, billing_month, total_energy_kwh, estimated_cost)
                                 VALUES (@userId, @houseId, @month, @kwh, @cost)
                                 ON DUPLICATE KEY UPDATE
                                     total_energy_kwh = @kwh, estimated_cost = @cost";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    cmd.Parameters.AddWithValue("@month", billingMonth);
                    cmd.Parameters.AddWithValue("@kwh", totalKwh);
                    cmd.Parameters.AddWithValue("@cost", estimatedCost);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public decimal GetCurrentMonthManualCumulativeKwh(int houseId)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1);
                string query = @"SELECT COALESCE(SUM(ul.energy_consumed_kwh), 0) 
                                 FROM usage_logs ul
                                 JOIN appliances a ON ul.appliance_id = a.id
                                 WHERE a.house_id = @houseId 
                                   AND ul.start_time >= @startOfMonth 
                                   AND ul.start_time < @endOfMonth";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@houseId", houseId);
                    cmd.Parameters.AddWithValue("@startOfMonth", startOfMonth);
                    cmd.Parameters.AddWithValue("@endOfMonth", endOfMonth);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        public void RecalculateHouseMonthlySummary(int userId, int houseId)
        {
            decimal schedulerKwh = GetCurrentMonthCumulativeKwh(houseId);
            decimal manualKwh = GetCurrentMonthManualCumulativeKwh(houseId);
            decimal totalKwh = schedulerKwh + manualKwh;

            decimal estimatedCost = SmartEnergyApp.Utils.TariffCalculator.CalculateBill(totalKwh);

            UpdateMonthlySummary(userId, houseId, totalKwh, estimatedCost);
        }

        // ── Helpers ──

        private Appliance MapAppliance(MySqlDataReader reader)
        {
            return new Appliance
            {
                Id = reader.GetInt32("id"),
                UserId = reader.GetInt32("user_id"),
                HouseId = reader.GetInt32("house_id"),
                CategoryId = reader.IsDBNull(reader.GetOrdinal("category_id")) ? (int?)null : reader.GetInt32("category_id"),
                Name = reader.GetString("name"),
                Type = reader.GetString("type"),
                PowerRatingWatts = reader.GetDecimal("power_rating_watts"),
                AvgDailyHours = reader.GetDecimal("avg_daily_hours"),
                IsActive = reader.GetBoolean("is_active"),
                SchedulerEnabled = reader.IsDBNull(reader.GetOrdinal("scheduler_enabled")) ? false : reader.GetBoolean("scheduler_enabled"),
                SchedulerIntervalMinutes = reader.IsDBNull(reader.GetOrdinal("scheduler_interval_minutes")) ? 60 : reader.GetInt32("scheduler_interval_minutes"),
                CreatedAt = reader.GetDateTime("created_at")
            };
        }

        // ── Per-Appliance Scheduler ──

        public List<Appliance> GetSchedulerEnabledAppliances()
        {
            var appliances = new List<Appliance>();
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"SELECT id, user_id, house_id, category_id, name, type,
                                         power_rating_watts, avg_daily_hours, is_active,
                                         scheduler_enabled, scheduler_interval_minutes, created_at
                                  FROM appliances WHERE is_active = 1 AND scheduler_enabled = 1";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appliances.Add(MapAppliance(reader));
                        }
                    }
                }
            }
            return appliances;
        }

        public void UpdateApplianceScheduler(int applianceId, bool enabled, int intervalMinutes)
        {
            using (MySqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE appliances SET scheduler_enabled = @enabled, scheduler_interval_minutes = @interval
                                 WHERE id = @id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@enabled", enabled);
                    cmd.Parameters.AddWithValue("@interval", intervalMinutes);
                    cmd.Parameters.AddWithValue("@id", applianceId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
