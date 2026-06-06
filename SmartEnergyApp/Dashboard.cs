using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Services;
using SmartEnergyApp.Utils;


namespace SmartEnergyApp
{
    public partial class Dashboard : Form
    {
        private int _userId;
        private Timer _refreshTimer;

        private readonly PredictionService _predictionService;
        private readonly RecommendationService _recommendationService;


        public Dashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;

            _predictionService = new PredictionService();
            _recommendationService = new RecommendationService();
            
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

                    // 1. Total Units Consumed for current month (from UsageLogs)
                    string unitsQuery = @"
                        SELECT IFNULL(SUM(ul.UnitsConsumed), 0) as total 
                        FROM UsageLogs ul
                        JOIN appliances a ON ul.appliances_idappliances = a.idappliances
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId AND MONTH(ul.UsageDate) = MONTH(NOW()) AND YEAR(ul.UsageDate) = YEAR(NOW())";
                    
                    decimal totalUnits = 0;

                    using (MySqlCommand cmd = new MySqlCommand(unitsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalUnits = reader.GetDecimal("total");
                            }
                        }
                    }

                    // 2. Appliance Count
                    string applianceQuery = @"
                        SELECT COUNT(*) 
                        FROM appliances a
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId";
                    int applianceCount = 0;
                    using (MySqlCommand cmd = new MySqlCommand(applianceQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        applianceCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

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

                    lblApplianceCount.Text = applianceCount.ToString();
                    lblLastUpdated.Text = $"Last Updated: {DateTime.Now.ToString("HH:mm:ss")}";

                    // 3. Prediction & recommendations (Smart Insights)
                    var prediction = _predictionService.GetPredictionForUser(_userId);
                    if (prediction != null)
                    {
                        lblForecastValue.Text =
                            $"{prediction.Month:D2}/{prediction.Year} - {prediction.PredictedUnits:0.##} kWh (Rs. {prediction.predictedAmount:0.##})";
                    }
                    else
                    {
                        lblForecastValue.Text = "No forecast available";
                    }

                    var recs = _recommendationService.GetRecommendationsForUser(_userId);
                    if (recs != null && recs.Count > 0)
                    {
                        int take = Math.Min(3, recs.Count);
                        System.Text.StringBuilder sb = new System.Text.StringBuilder();
                        for (int i = 0; i < take; i++)
                        {
                            sb.AppendLine($"[{recs[i].priority}] {recs[i].message}");
                        }
                        lblRecValue.Text = sb.ToString().TrimEnd();
                    }
                    else
                    {
                        lblRecValue.Text = "Loading tips...";
                    }

                    // 5. Chart Data (Appliance-wise consumption)
                    string chartQuery = @"

                        SELECT a.Name as name, SUM(ul.UnitsConsumed) as consumption 
                        FROM UsageLogs ul 
                        JOIN appliances a ON ul.appliances_idappliances = a.idappliances 
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId 
                        GROUP BY a.Name";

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
            catch (Exception)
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

        private void chartAppliances_Click(object sender, EventArgs e)
        {

        }

        private void btnHouses_Click(object sender, EventArgs e)
        {
            HousesForm hf = new HousesForm(_userId);
            hf.ShowDialog();
            LoadDashboardData();
        }

        private void btnTariffs_Click(object sender, EventArgs e)
        {
            TariffsForm tf = new TariffsForm();
            tf.ShowDialog();
        }

        private void panelAppliances_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
