using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;

namespace SmartEnergyApp
{
    public partial class HousesForm : Form
    {
        private int _userId;
        private int _selectedHouseId = 0;

        public HousesForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void HousesForm_Load(object sender, EventArgs e)
        {
            LoadTariffTypes();
            LoadHouses();
        }

        private void LoadTariffTypes()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT idTariffTypes, Name FROM TariffTypes";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            cmbTariffType.DisplayMember = "Name";
                            cmbTariffType.ValueMember = "idTariffTypes";
                            cmbTariffType.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tariff types: " + ex.Message);
            }
        }

        private void LoadHouses()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT h.idHouses AS id, h.HouseName AS 'House Name', h.MeterNumber AS 'Meter Number', h.address AS 'Address', t.Name AS 'Tariff Type', h.TariffTypes_idTariffTypes AS 'TariffId'
                        FROM Houses h
                        JOIN TariffTypes t ON h.TariffTypes_idTariffTypes = t.idTariffTypes
                        WHERE h.User_idUser = @userId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvHouses.DataSource = dt;
                            if (dgvHouses.Columns.Contains("id"))
                            {
                                dgvHouses.Columns["id"].Visible = false;
                            }
                            if (dgvHouses.Columns.Contains("TariffId"))
                            {
                                dgvHouses.Columns["TariffId"].Visible = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading houses: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHouseName.Text) || string.IsNullOrWhiteSpace(txtMeterNumber.Text) || cmbTariffType.SelectedValue == null)
            {
                MessageBox.Show("Please provide a valid House Name, Meter Number, and Tariff Type.");
                return;
            }

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Houses (HouseName, MeterNumber, address, User_idUser, TariffTypes_idTariffTypes) 
                        VALUES (@name, @meter, @address, @userId, @tariffId)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtHouseName.Text.Trim());
                        cmd.Parameters.AddWithValue("@meter", txtMeterNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@tariffId", Convert.ToInt32(cmbTariffType.SelectedValue));
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadHouses();
                MessageBox.Show("House added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding house: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedHouseId == 0)
            {
                MessageBox.Show("Please select a house to update.");
                return;
            }

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        UPDATE Houses 
                        SET HouseName = @name, MeterNumber = @meter, address = @address, TariffTypes_idTariffTypes = @tariffId 
                        WHERE idHouses = @id AND User_idUser = @userId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _selectedHouseId);
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@name", txtHouseName.Text.Trim());
                        cmd.Parameters.AddWithValue("@meter", txtMeterNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@tariffId", Convert.ToInt32(cmbTariffType.SelectedValue));
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadHouses();
                MessageBox.Show("House updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating house: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedHouseId == 0)
            {
                MessageBox.Show("Please select a house to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this house? This will delete all associated appliances and usage logs.", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Houses WHERE idHouses = @id AND User_idUser = @userId";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", _selectedHouseId);
                            cmd.Parameters.AddWithValue("@userId", _userId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    ClearInputs();
                    LoadHouses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting house: " + ex.Message);
                }
            }
        }

        private void dgvHouses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHouses.Rows[e.RowIndex];
                _selectedHouseId = Convert.ToInt32(row.Cells["id"].Value);
                txtHouseName.Text = row.Cells["House Name"].Value.ToString();
                txtMeterNumber.Text = row.Cells["Meter Number"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                cmbTariffType.SelectedValue = Convert.ToInt32(row.Cells["TariffId"].Value);
            }
        }

        private void ClearInputs()
        {
            _selectedHouseId = 0;
            txtHouseName.Clear();
            txtMeterNumber.Clear();
            txtAddress.Clear();
            if (cmbTariffType.Items.Count > 0)
            {
                cmbTariffType.SelectedIndex = 0;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
