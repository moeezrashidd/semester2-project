using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;

namespace SmartEnergyApp
{
    public partial class UsageForm : Form
    {
        private int _userId;

        public UsageForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void UsageForm_Load(object sender, EventArgs e)
        {
            LoadAppliances();
            dtpStartTime.Value = DateTime.Now;
        }

        private void LoadAppliances()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, name, power_rating_watts, house_id FROM appliances WHERE user_id = @userId AND is_active = 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            cmbAppliance.DisplayMember = "name";
                            cmbAppliance.ValueMember = "id";
                            cmbAppliance.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appliances: " + ex.Message);
            }
        }

        private void btnLogUsage_Click(object sender, EventArgs e)
        {
            if (cmbAppliance.SelectedValue == null)
            {
                MessageBox.Show("Please select an appliance.");
                return;
            }

            int applianceId = Convert.ToInt32(cmbAppliance.SelectedValue);
            DateTime startTime = dtpStartTime.Value;
            decimal hours = numHours.Value;
            if (hours <= 0)
            {
                MessageBox.Show("Please enter valid usage hours.");
                return;
            }

            DateTime endTime = startTime.AddHours((double)hours);
            decimal durationMinutes = hours * 60;

            // Get Wattage and HouseId from combo box selected row
            DataRowView rowView = cmbAppliance.SelectedItem as DataRowView;
            decimal wattage = Convert.ToDecimal(rowView["power_rating_watts"]);
            int houseId = Convert.ToInt32(rowView["house_id"]);
            decimal energyKwh = (wattage * hours) / 1000m;

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO usage_logs (appliance_id, user_id, start_time, end_time, duration_minutes, energy_consumed_kwh) 
                        VALUES (@appId, @userId, @start, @end, @duration, @energy)
                        ON DUPLICATE KEY UPDATE 
                            end_time = @end, 
                            duration_minutes = @duration, 
                            energy_consumed_kwh = @energy";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@appId", applianceId);
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@start", startTime);
                        cmd.Parameters.AddWithValue("@end", endTime);
                        cmd.Parameters.AddWithValue("@duration", durationMinutes);
                        cmd.Parameters.AddWithValue("@energy", energyKwh);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Recalculate monthly summary for this house to reflect manual logs
                var billingRepo = new BillingRepository();
                billingRepo.RecalculateHouseMonthlySummary(_userId, houseId);

                MessageBox.Show("Usage logged successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logging usage: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
