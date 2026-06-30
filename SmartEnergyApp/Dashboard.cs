using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;
using SmartEnergyApp.Services;
using SmartEnergyApp.Utils;

namespace SmartEnergyApp
{
    public partial class Dashboard : Form
    {
        private int _userId;
        private Timer _refreshTimer;
        private UsageSchedulerService _schedulerService;
        private bool _isInitializingFilter = true;

        public Dashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Set up UI refresh timer
            _refreshTimer = new Timer();
            _refreshTimer.Interval = 5000; // 5 seconds
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            // Start usage scheduler service (manages 11:59 PM daily logs & 1-hour billing recalc)
            _schedulerService = new UsageSchedulerService();
            _schedulerService.OnBudgetWarningTriggered += SchedulerService_OnBudgetWarningTriggered;
            _schedulerService.Start();

            // Populate the house filtering dropdown
            PopulateHouseFilter();
            _isInitializingFilter = false;

            // Load initial dashboard statistics
            LoadDashboardData();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Clean up timers
            _refreshTimer?.Stop();
            _schedulerService?.Stop();
            base.OnFormClosing(e);
        }

        private void SchedulerService_OnBudgetWarningTriggered(int houseId, decimal cumulativeCost, decimal percentUsed)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SchedulerService_OnBudgetWarningTriggered(houseId, cumulativeCost, percentUsed)));
                return;
            }

            try
            {
                var houseRepo = new HouseRepository();
                var house = houseRepo.GetHouseById(houseId);
                string houseName = house != null ? house.Name : $"House {houseId}";

                MessageBox.Show(
                    $"[BUDGET ALERT] '{houseName}' has consumed Rs. {cumulativeCost:F2} " +
                    $"which is {percentUsed:F1}% of its monthly budget limit!",
                    "Budget Limit Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying budget warning: {ex.Message}");
            }
        }

        private void PopulateHouseFilter()
        {
            try
            {
                var houseRepo = new HouseRepository();
                var houses = houseRepo.GetHousesByUserId(_userId);
                
                var filterList = new List<House>
                {
                    new House { Id = -1, Name = "All Houses" }
                };
                filterList.AddRange(houses);

                _isInitializingFilter = true;
                cmbHouseFilter.DataSource = filterList;
                cmbHouseFilter.DisplayMember = "Name";
                cmbHouseFilter.ValueMember = "Id";
                _isInitializingFilter = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading house filter: {ex.Message}");
            }
        }

        private void cmbHouseFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitializingFilter)
            {
                LoadDashboardData();
            }
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                int selectedHouseId = -1;
                if (cmbHouseFilter.SelectedValue is int hId)
                {
                    selectedHouseId = hId;
                }

                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // 1. Total Units Consumed for current month
                    string currentMonthStr = DateTime.Now.ToString("yyyy-MM");
                    string unitsQuery;
                    if (selectedHouseId > 0)
                    {
                        unitsQuery = @"
                            SELECT IFNULL(total_energy_kwh, 0) as total, IFNULL(estimated_cost, 0) as cost 
                            FROM monthly_summary 
                            WHERE user_id = @userId AND house_id = @houseId 
                              AND DATE_FORMAT(billing_month, '%Y-%m') = @currentMonth";
                    }
                    else
                    {
                        unitsQuery = @"
                            SELECT IFNULL(SUM(total_energy_kwh), 0) as total, IFNULL(SUM(estimated_cost), 0) as cost 
                            FROM monthly_summary 
                            WHERE user_id = @userId 
                              AND DATE_FORMAT(billing_month, '%Y-%m') = @currentMonth";
                    }
                    
                    decimal totalUnits = 0;
                    decimal estBill = 0;

                    using (MySqlCommand cmd = new MySqlCommand(unitsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@currentMonth", currentMonthStr);
                        if (selectedHouseId > 0)
                        {
                            cmd.Parameters.AddWithValue("@houseId", selectedHouseId);
                        }

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalUnits = reader.GetDecimal("total");
                                estBill = reader.GetDecimal("cost");
                            }
                        }
                    }

                    // 2. Appliance Count
                    string applianceQuery;
                    if (selectedHouseId > 0)
                    {
                        applianceQuery = "SELECT COUNT(*) FROM appliances WHERE user_id = @userId AND house_id = @houseId";
                    }
                    else
                    {
                        applianceQuery = "SELECT COUNT(*) FROM appliances WHERE user_id = @userId";
                    }

                    int applianceCount = 0;
                    using (MySqlCommand cmd = new MySqlCommand(applianceQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        if (selectedHouseId > 0)
                        {
                            cmd.Parameters.AddWithValue("@houseId", selectedHouseId);
                        }
                        applianceCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    lblTotalUnits.Text = totalUnits.ToString("0.##") + " kWh";
                    
                    // Display estimated bill
                    lblEstimatedBill.Text = "Rs. " + estBill.ToString("0.##");

                    // Handle budget warning labeling
                    if (selectedHouseId > 0)
                    {
                        var houseRepo = new HouseRepository();
                        var house = houseRepo.GetHouseById(selectedHouseId);
                        if (house != null && house.MonthlyBudget > 0)
                        {
                            decimal percent = (estBill / house.MonthlyBudget) * 100;
                            if (percent >= 80)
                            {
                                lblAlert.Text = $"Alert: {percent:0.##}% Budget Used!";
                                lblAlert.ForeColor = Color.Red;
                            }
                            else
                            {
                                lblAlert.Text = $"Budget: {percent:0.##}% Used";
                                lblAlert.ForeColor = Color.Green;
                            }
                        }
                        else
                        {
                            SetDefaultAlertLabel(totalUnits);
                        }
                    }
                    else
                    {
                        SetDefaultAlertLabel(totalUnits);
                    }

                    lblApplianceCount.Text = applianceCount.ToString();
                    lblLastUpdated.Text = $"Last Updated: {DateTime.Now.ToString("HH:mm:ss")}";

                    // Chart Data: combine usage_logs (manual) + daily_logs (scheduler) 
                    string chartQuery;
                    if (selectedHouseId > 0)
                    {
                        chartQuery = @"
                            SELECT name, SUM(consumption) as consumption FROM (
                                SELECT a.name, u.energy_consumed_kwh as consumption
                                FROM usage_logs u 
                                JOIN appliances a ON u.appliance_id = a.id 
                                WHERE u.user_id = @userId AND a.house_id = @houseId
                                UNION ALL
                                SELECT 'Scheduled Usage' as name, d.kwh_consumed as consumption
                                FROM daily_logs d
                                WHERE d.user_id = @userId AND d.house_id = @houseId
                            ) combined
                            GROUP BY name";
                    }
                    else
                    {
                        chartQuery = @"
                            SELECT name, SUM(consumption) as consumption FROM (
                                SELECT a.name, u.energy_consumed_kwh as consumption
                                FROM usage_logs u 
                                JOIN appliances a ON u.appliance_id = a.id 
                                WHERE u.user_id = @userId
                                UNION ALL
                                SELECT 'Scheduled Usage' as name, d.kwh_consumed as consumption
                                FROM daily_logs d
                                WHERE d.user_id = @userId
                            ) combined
                            GROUP BY name";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(chartQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        if (selectedHouseId > 0)
                        {
                            cmd.Parameters.AddWithValue("@houseId", selectedHouseId);
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            chartAppliances.Series.Clear();
                            chartAppliances.Annotations.Clear();
                            chartAppliances.DataSource = null;

                            if (dt.Rows.Count > 0)
                            {
                                chartAppliances.Series.Add("Consumption");
                                chartAppliances.Series["Consumption"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                                chartAppliances.Series["Consumption"].XValueMember = "name";
                                chartAppliances.Series["Consumption"].YValueMembers = "consumption";
                                chartAppliances.DataSource = dt;
                                chartAppliances.DataBind();
                            }
                            else
                            {
                                // Show "No Data" message when chart is empty
                                var noDataSeries = chartAppliances.Series.Add("NoData");
                                noDataSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                                var annotation = new System.Windows.Forms.DataVisualization.Charting.TextAnnotation();
                                annotation.Text = "No usage data available.\nLog appliance usage to see the chart.";
                                annotation.ForeColor = Color.FromArgb(107, 114, 128);
                                annotation.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
                                annotation.X = 25;
                                annotation.Y = 40;
                                chartAppliances.Annotations.Add(annotation);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Timer tick dashboard update exception: {ex.Message}");
            }
        }

        private void SetDefaultAlertLabel(decimal totalUnits)
        {
            if (totalUnits > 250)
            {
                lblAlert.Text = "High Usage Detected!";
                lblAlert.ForeColor = Color.Red;
            }
            else
            {
                lblAlert.Text = "Usage Normal";
                lblAlert.ForeColor = Color.Green;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _refreshTimer.Stop();
            _schedulerService?.Stop();
            
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnManageAppliances_Click(object sender, EventArgs e)
        {
            ApplianceForm af = new ApplianceForm(_userId);
            af.ShowDialog();
            LoadDashboardData();
        }

        private void btnLogUsage_Click(object sender, EventArgs e)
        {
            UsageForm uf = new UsageForm(_userId);
            uf.ShowDialog();
            LoadDashboardData();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm rf = new ReportsForm(_userId);
            rf.ShowDialog();
        }

        private void btnManageHouses_Click(object sender, EventArgs e)
        {
            var hmf = new HouseManagementForm(_userId);
            hmf.ShowDialog();
            PopulateHouseFilter();
            LoadDashboardData();
        }

        private void btnRecommendations_Click(object sender, EventArgs e)
        {
            var rf = new RecommendationsForm(_userId);
            rf.ShowDialog();
        }

        private void btnSchedulerSettings_Click(object sender, EventArgs e)
        {
            var ssf = new SchedulerSettingsForm(_userId, _schedulerService);
            ssf.ShowDialog();
            LoadDashboardData();
        }

        private void chartAppliances_Click(object sender, EventArgs e)
        {
        }

        private void panelAppliances_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
