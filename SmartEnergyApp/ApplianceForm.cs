using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp
{
    public partial class ApplianceForm : Form
    {
        private readonly int _userId;
        private int _selectedApplianceId = 0;
        private readonly HouseRepository _houseRepo;
        private readonly ApplianceCategoryRepository _categoryRepo;
        private bool _isInitializing = true;

        public ApplianceForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _houseRepo = new HouseRepository();
            _categoryRepo = new ApplianceCategoryRepository();
        }

        private void ApplianceForm_Load(object sender, EventArgs e)
        {
            _isInitializing = true;
            StyleControls();
            LoadHouses();
            LoadCategories();
            _isInitializing = false;
            LoadAppliances();
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ForeColor = Color.FromArgb(31, 41, 55);
            dgvAppliances.BackgroundColor = Color.White;
            dgvAppliances.ForeColor = Color.Black;
            dgvAppliances.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void LoadHouses()
        {
            try
            {
                var houses = _houseRepo.GetHousesByUserId(_userId);
                
                // Load filter combo
                var filterList = new List<House>
                {
                    new House { Id = -1, Name = "All Houses" }
                };
                filterList.AddRange(houses);
                cmbHouseFilter.DataSource = filterList;
                cmbHouseFilter.DisplayMember = "Name";
                cmbHouseFilter.ValueMember = "Id";

                // Load edit combo
                var editList = new List<House>(houses);
                cmbHouse.DataSource = editList;
                cmbHouse.DisplayMember = "Name";
                cmbHouse.ValueMember = "Id";

                if (houses.Count == 0)
                {
                    MessageBox.Show("Please add a house first in 'Manage Houses' before creating appliances.", 
                                    "No House Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnAdd.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading houses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryRepo.GetAllCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbHouseFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                LoadAppliances();
            }
        }

        private void LoadAppliances()
        {
            try
            {
                int filterHouseId = -1;
                if (cmbHouseFilter.SelectedValue is int hId)
                {
                    filterHouseId = hId;
                }

                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT a.id, a.name as 'Appliance Name', a.type as 'Type', 
                               a.power_rating_watts as 'Wattage', a.avg_daily_hours as 'Avg. Daily Hours',
                               IFNULL(c.category_name, 'N/A') as 'Category', h.house_name as 'House',
                               CASE WHEN a.scheduler_enabled = 1 THEN 'ON' ELSE 'OFF' END as 'Scheduler',
                               a.scheduler_interval_minutes as 'Interval (min)',
                               a.house_id, a.category_id, a.scheduler_enabled
                        FROM appliances a
                        LEFT JOIN appliance_categories c ON a.category_id = c.id
                        LEFT JOIN houses h ON a.house_id = h.id
                        WHERE a.user_id = @userId AND a.is_active = 1";

                    if (filterHouseId > 0)
                    {
                        query += " AND a.house_id = @houseId";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        if (filterHouseId > 0)
                        {
                            cmd.Parameters.AddWithValue("@houseId", filterHouseId);
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvAppliances.DataSource = dt;
                            
                            // Hide IDs in the Grid
                            if (dgvAppliances.Columns.Contains("id")) dgvAppliances.Columns["id"].Visible = false;
                            if (dgvAppliances.Columns.Contains("house_id")) dgvAppliances.Columns["house_id"].Visible = false;
                            if (dgvAppliances.Columns.Contains("category_id")) dgvAppliances.Columns["category_id"].Visible = false;
                            if (dgvAppliances.Columns.Contains("scheduler_enabled")) dgvAppliances.Columns["scheduler_enabled"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appliances: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string type = txtType.Text.Trim();
            decimal wattage = numWattage.Value;
            decimal avgHours = numAvgHours.Value;
            int? houseId = cmbHouse.SelectedValue as int?;
            int? categoryId = cmbCategory.SelectedValue as int?;
            bool schedulerEnabled = chkSchedulerEnabled.Checked;
            int intervalMin = (int)numSchedulerInterval.Value;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type) || wattage <= 0 || !houseId.HasValue || houseId.Value <= 0)
            {
                MessageBox.Show("Please fill Name, Type, positive Wattage, and select a valid House.", 
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO appliances (user_id, house_id, category_id, name, type, power_rating_watts, avg_daily_hours, is_active, scheduler_enabled, scheduler_interval_minutes) 
                                     VALUES (@userId, @houseId, @categoryId, @name, @type, @wattage, @avgHours, 1, @schedEnabled, @schedInterval)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@houseId", houseId.Value);
                        cmd.Parameters.AddWithValue("@categoryId", categoryId.HasValue ? (object)categoryId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@type", type);
                        cmd.Parameters.AddWithValue("@wattage", wattage);
                        cmd.Parameters.AddWithValue("@avgHours", avgHours);
                        cmd.Parameters.AddWithValue("@schedEnabled", schedulerEnabled);
                        cmd.Parameters.AddWithValue("@schedInterval", intervalMin);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadAppliances();
                MessageBox.Show("Appliance added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding appliance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedApplianceId == 0)
            {
                MessageBox.Show("Please select an appliance from the grid to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string type = txtType.Text.Trim();
            decimal wattage = numWattage.Value;
            decimal avgHours = numAvgHours.Value;
            int? houseId = cmbHouse.SelectedValue as int?;
            int? categoryId = cmbCategory.SelectedValue as int?;
            bool schedulerEnabled = chkSchedulerEnabled.Checked;
            int intervalMin = (int)numSchedulerInterval.Value;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type) || wattage <= 0 || !houseId.HasValue || houseId.Value <= 0)
            {
                MessageBox.Show("Please fill Name, Type, positive Wattage, and select a valid House.", 
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE appliances 
                                     SET name = @name, type = @type, power_rating_watts = @wattage, 
                                         house_id = @houseId, category_id = @categoryId, avg_daily_hours = @avgHours,
                                         scheduler_enabled = @schedEnabled, scheduler_interval_minutes = @schedInterval 
                                     WHERE id = @id AND user_id = @userId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _selectedApplianceId);
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@houseId", houseId.Value);
                        cmd.Parameters.AddWithValue("@categoryId", categoryId.HasValue ? (object)categoryId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@type", type);
                        cmd.Parameters.AddWithValue("@wattage", wattage);
                        cmd.Parameters.AddWithValue("@avgHours", avgHours);
                        cmd.Parameters.AddWithValue("@schedEnabled", schedulerEnabled);
                        cmd.Parameters.AddWithValue("@schedInterval", intervalMin);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadAppliances();
                MessageBox.Show("Appliance updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating appliance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedApplianceId == 0)
            {
                MessageBox.Show("Please select an appliance from the grid to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this appliance?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        // Soft delete appliance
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
                    MessageBox.Show("Appliance deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting appliance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvAppliances_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvAppliances.Rows[e.RowIndex];
                    _selectedApplianceId = Convert.ToInt32(row.Cells["id"].Value);
                    txtName.Text = row.Cells["Appliance Name"].Value.ToString();
                    txtType.Text = row.Cells["Type"].Value.ToString();
                    numWattage.Value = Convert.ToDecimal(row.Cells["Wattage"].Value);
                    numAvgHours.Value = Convert.ToDecimal(row.Cells["Avg. Daily Hours"].Value);
                    
                    if (row.Cells["house_id"].Value != DBNull.Value)
                    {
                        cmbHouse.SelectedValue = Convert.ToInt32(row.Cells["house_id"].Value);
                    }

                    if (row.Cells["category_id"].Value != DBNull.Value)
                    {
                        cmbCategory.SelectedValue = Convert.ToInt32(row.Cells["category_id"].Value);
                    }

                    // Populate scheduler fields
                    if (row.Cells["scheduler_enabled"].Value != DBNull.Value)
                    {
                        chkSchedulerEnabled.Checked = Convert.ToBoolean(row.Cells["scheduler_enabled"].Value);
                    }
                    if (row.Cells["Interval (min)"].Value != DBNull.Value)
                    {
                        numSchedulerInterval.Value = Convert.ToDecimal(row.Cells["Interval (min)"].Value);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error populating fields from grid click: " + ex.Message);
                }
            }
        }

        private void ClearInputs()
        {
            _selectedApplianceId = 0;
            txtName.Clear();
            txtType.Clear();
            numWattage.Value = 0;
            numAvgHours.Value = 0;
            chkSchedulerEnabled.Checked = false;
            numSchedulerInterval.Value = 60;
            
            if (cmbHouse.Items.Count > 0) cmbHouse.SelectedIndex = 0;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
