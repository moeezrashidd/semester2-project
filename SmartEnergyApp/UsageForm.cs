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
                    string query = @"
                        SELECT a.idappliances AS id, a.Name AS name, a.PowerWatts AS power_rating_watts 
                        FROM appliances a
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId";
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

            // Get Wattage from combo box selected row
            DataRowView rowView = cmbAppliance.SelectedItem as DataRowView;
            decimal wattage = Convert.ToDecimal(rowView["power_rating_watts"]);
            decimal energyKwh = (wattage * hours) / 1000m;

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO UsageLogs (UsageDate, HoursUsed, UnitsConsumed, appliances_idappliances) 
                        VALUES (@usageDate, @hours, @energy, @appId)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@appId", applianceId);
                        cmd.Parameters.AddWithValue("@usageDate", startTime.Date);
                        cmd.Parameters.AddWithValue("@hours", hours);
                        cmd.Parameters.AddWithValue("@energy", energyKwh);
                        cmd.ExecuteNonQuery();
                    }
                }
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
