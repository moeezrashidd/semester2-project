using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Utils;

namespace SmartEnergyApp
{
    public partial class Dashboard : Form
    {
        private int _userId;
        private Timer _refreshTimer;

        public Dashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;
            
            // Set up timer
            _refreshTimer = new Timer();
            _refreshTimer.Interval = 5000; // 5 seconds
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // 1. Total Units Consumed for current month
                    string unitsQuery = @"
                        SELECT IFNULL(total_energy_kwh, 0) as total, IFNULL(estimated_cost, 0) as cost 
                        FROM monthly_summary 
                        WHERE user_id = @userId AND DATE_FORMAT(billing_month, '%Y-%m') = DATE_FORMAT(NOW(), '%Y-%m')";
                    
                    decimal totalUnits = 0;
                    decimal estBill = 0;

                    using (MySqlCommand cmd = new MySqlCommand(unitsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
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
                    string applianceQuery = "SELECT COUNT(*) FROM appliances WHERE user_id = @userId";
                    int applianceCount = 0;
                    using (MySqlCommand cmd = new MySqlCommand(applianceQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        applianceCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (MySqlCommand cmd = new MySqlCommand(unitsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        using (MySqlDataReader res = cmd.ExecuteReader())
                        {
                            if (res.Read())
                            {
                                decimal totalUnits = Convert.ToDecimal(res["total_units_consumed"]);
                                lblTotalUnits.Text = totalUnits.ToString("0.##") + " kWh";
                                
                                // Dynamically calculate bill using new progressive tiers
                                decimal estimatedBill = TariffCalculator.CalculateBill(totalUnits);
                                lblEstimatedBill.Text = "Rs. " + estimatedBill.ToString("0.##");

                                if (totalUnits > 250)
                                {
                                    lblAlert.Text = "High Usage Detected!";
                                    lblAlert.ForeColor = System.Drawing.Color.Red;
                                }
                                else
                                {
                                    lblAlert.Text = "Usage Normal";
                                    lblAlert.ForeColor = System.Drawing.Color.Green;
                                }
                            }
                        }
                    }

                    lblApplianceCount.Text = applianceCount.ToString();
                    lblLastUpdated.Text = $"Last Updated: {DateTime.Now.ToString("HH:mm:ss")}";

                    // 5. Chart Data (Appliance-wise consumption)
                    string chartQuery = @"
                        SELECT a.name, SUM(u.energy_consumed_kwh) as consumption 
                        FROM usage_logs u 
                        JOIN appliances a ON u.appliance_id = a.id 
                        WHERE u.user_id = @userId 
                        GROUP BY a.name";

                    using (MySqlCommand cmd = new MySqlCommand(chartQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            chartAppliances.Series.Clear();
                            chartAppliances.Series.Add("Consumption");
                            chartAppliances.Series["Consumption"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                            chartAppliances.Series["Consumption"].XValueMember = "name";
                            chartAppliances.Series["Consumption"].YValueMembers = "consumption";
                            chartAppliances.DataSource = dt;
                            chartAppliances.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _refreshTimer.Stop();
                // Optionally log exception silently since this is a timer
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _refreshTimer.Stop();
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnManageAppliances_Click(object sender, EventArgs e)
        {
            ApplianceForm af = new ApplianceForm(_userId);
            af.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void btnLogUsage_Click(object sender, EventArgs e)
        {
            UsageForm uf = new UsageForm(_userId);
            uf.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm rf = new ReportsForm(_userId);
            rf.ShowDialog();
        }
    }
}
