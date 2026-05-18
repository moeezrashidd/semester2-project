using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;

namespace SmartEnergyApp
{
    public partial class ApplianceForm : Form
    {
        private int _userId;
        private int _selectedApplianceId = 0;

        public ApplianceForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void ApplianceForm_Load(object sender, EventArgs e)
        {
            LoadAppliances();
        }

        private void LoadAppliances()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, name, type, power_rating_watts, created_at FROM appliances WHERE user_id = @userId AND is_active = 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvAppliances.DataSource = dt;
                            if (dgvAppliances.Columns.Contains("id"))
                            {
                                dgvAppliances.Columns["id"].Visible = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appliances: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtType.Text) || numWattage.Value <= 0)
            {
                MessageBox.Show("Please provide valid name, type, and wattage.");
                return;
            }

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO appliances (user_id, name, type, power_rating_watts, is_active) VALUES (@userId, @name, @type, @wattage, 1)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@type", txtType.Text.Trim());
                        cmd.Parameters.AddWithValue("@wattage", numWattage.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadAppliances();
                MessageBox.Show("Appliance added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding appliance: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedApplianceId == 0)
            {
                MessageBox.Show("Please select an appliance to update.");
                return;
            }

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE appliances SET name = @name, type = @type, power_rating_watts = @wattage WHERE id = @id AND user_id = @userId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _selectedApplianceId);
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@type", txtType.Text.Trim());
                        cmd.Parameters.AddWithValue("@wattage", numWattage.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadAppliances();
                MessageBox.Show("Appliance updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating appliance: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedApplianceId == 0)
            {
                MessageBox.Show("Please select an appliance to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this appliance?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        // Soft delete
                        string query = "UPDATE appliances SET is_active = 0 WHERE id = @id AND user_id = @userId";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", _selectedApplianceId);
                            cmd.Parameters.AddWithValue("@userId", _userId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    ClearInputs();
                    LoadAppliances();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting appliance: " + ex.Message);
                }
            }
        }

        private void dgvAppliances_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAppliances.Rows[e.RowIndex];
                _selectedApplianceId = Convert.ToInt32(row.Cells["id"].Value);
                txtName.Text = row.Cells["name"].Value.ToString();
                txtType.Text = row.Cells["type"].Value.ToString();
                numWattage.Value = Convert.ToDecimal(row.Cells["power_rating_watts"].Value);
            }
        }

        private void ClearInputs()
        {
            _selectedApplianceId = 0;
            txtName.Clear();
            txtType.Clear();
            numWattage.Value = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
