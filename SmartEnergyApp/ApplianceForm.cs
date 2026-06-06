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
        private int _currentHouseId = 0;


        public ApplianceForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void ApplianceForm_Load(object sender, EventArgs e)
        {
            LoadAppliances();
        }

        private int ResolveCurrentHouseId(MySqlConnection conn)
        {
            string query = @"SELECT idHouses FROM Houses WHERE User_idUser = @userId ORDER BY idHouses LIMIT 1";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@userId", _userId);
                object res = cmd.ExecuteScalar();
                if (res == null || res == DBNull.Value) return 0;
                return Convert.ToInt32(res);
            }
        }

        private int ResolveCategoryId(MySqlConnection conn, string categoryName)
        {
            string query = @"SELECT idapplianceCategories FROM applianceCategories WHERE categoryName = @categoryName LIMIT 1";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@categoryName", categoryName);
                object res = cmd.ExecuteScalar();
                if (res == null || res == DBNull.Value) return 0;
                return Convert.ToInt32(res);
            }
        }

        private void LoadAppliances()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    _currentHouseId = ResolveCurrentHouseId(conn);
                    if (_currentHouseId == 0)
                    {
                        MessageBox.Show("No house found for this user. Please add a house first.");
                        dgvAppliances.DataSource = null;
                        return;
                    }

                    string query = @"
                        SELECT a.idappliances AS id, a.Name AS Name, c.categoryName AS type, a.PowerWatts AS power 
                        FROM appliances a
                        JOIN applianceCategories c ON a.applianceCategories_idapplianceCategories = c.idapplianceCategories
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId";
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

                    // Find or create user's house
                    int houseId = 0;
                    string getHouseQuery = "SELECT idHouses FROM Houses WHERE User_idUser = @userId LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(getHouseQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            houseId = Convert.ToInt32(result);
                        }
                    }

                    if (houseId == 0)
                    {
                        int tariffTypeId = 1;
                        string getTariffQuery = "SELECT idTariffTypes FROM TariffTypes LIMIT 1";
                        using (MySqlCommand cmd = new MySqlCommand(getTariffQuery, conn))
                        {
                            object tariffResult = cmd.ExecuteScalar();
                            if (tariffResult != null)
                            {
                                tariffTypeId = Convert.ToInt32(tariffResult);
                            }
                        }

                        string insertHouseQuery = "INSERT INTO Houses (HouseName, MeterNumber, address, User_idUser, TariffTypes_idTariffTypes) VALUES ('Default House', 'MTR-TEMP', 'Primary Address', @userId, @tariffId)";
                        using (MySqlCommand cmd = new MySqlCommand(insertHouseQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", _userId);
                            cmd.Parameters.AddWithValue("@tariffId", tariffTypeId);
                            cmd.ExecuteNonQuery();
                            houseId = (int)cmd.LastInsertedId;
                        }
                    }

                    // Find or create category
                    int categoryId = 0;
                    string categoryName = txtType.Text.Trim();
                    string getCategoryQuery = "SELECT idapplianceCategories FROM applianceCategories WHERE categoryName = @name LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(getCategoryQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", categoryName);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            categoryId = Convert.ToInt32(result);
                        }
                    }

                    if (categoryId == 0)
                    {
                        string insertCategoryQuery = "INSERT INTO applianceCategories (categoryName) VALUES (@name)";
                        using (MySqlCommand cmd = new MySqlCommand(insertCategoryQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", categoryName);
                            cmd.ExecuteNonQuery();
                            categoryId = (int)cmd.LastInsertedId;
                        }
                    }

                    string query = "INSERT INTO appliances (Name, Quantity, PowerWatts, applianceCategories_idapplianceCategories, Houses_idHouses) VALUES (@name, 1, @wattage, @categoryId, @houseId)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@wattage", numWattage.Value);
                        cmd.Parameters.AddWithValue("@categoryId", categoryId);
                        cmd.Parameters.AddWithValue("@houseId", houseId);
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

                    // Find or create category
                    int categoryId = 0;
                    string categoryName = txtType.Text.Trim();
                    string getCategoryQuery = "SELECT idapplianceCategories FROM applianceCategories WHERE categoryName = @name LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(getCategoryQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", categoryName);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            categoryId = Convert.ToInt32(result);
                        }
                    }

                    if (categoryId == 0)
                    {
                        string insertCategoryQuery = "INSERT INTO applianceCategories (categoryName) VALUES (@name)";
                        using (MySqlCommand cmd = new MySqlCommand(insertCategoryQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", categoryName);
                            cmd.ExecuteNonQuery();
                            categoryId = (int)cmd.LastInsertedId;
                        }
                    }

                    string query = "UPDATE appliances SET Name = @name, PowerWatts = @wattage, applianceCategories_idapplianceCategories = @categoryId WHERE idappliances = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _selectedApplianceId);
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@wattage", numWattage.Value);
                        cmd.Parameters.AddWithValue("@categoryId", categoryId);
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
                        string query = "DELETE FROM appliances WHERE idappliances = @id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", _selectedApplianceId);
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
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtType.Text = row.Cells["type"].Value.ToString();
                numWattage.Value = Convert.ToDecimal(row.Cells["power"].Value);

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
