using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;
using SmartEnergyApp.Services;

namespace SmartEnergyApp
{
    public partial class HouseManagementForm : Form
    {
        private readonly HouseService _houseService;
        private readonly TariffTypeRepository _tariffRepo;
        private readonly MeterRepository _meterRepo;
        private readonly int _userId;
        private int _selectedHouseId = -1;

        public HouseManagementForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _houseService = new HouseService();
            _tariffRepo = new TariffTypeRepository();
            _meterRepo = new MeterRepository();
        }

        private void HouseManagementForm_Load(object sender, EventArgs e)
        {
            StyleControls();
            LoadTariffTypes();
            LoadHouses();
            ResetForm();
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ForeColor = Color.FromArgb(31, 41, 55);
            dgvHouses.BackgroundColor = Color.White;
            dgvHouses.ForeColor = Color.Black;
            dgvHouses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void LoadTariffTypes()
        {
            try
            {
                var types = _tariffRepo.GetAllTariffTypes();
                cmbTariffType.DataSource = types;
                cmbTariffType.DisplayMember = "Name";
                cmbTariffType.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tariff types: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHouses()
        {
            try
            {
                DataTable dt = _houseService.GetUserHousesAsDataTable(_userId);
                dgvHouses.DataSource = dt;
                
                if (dgvHouses.Columns.Contains("id"))
                    dgvHouses.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading houses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            _selectedHouseId = -1;
            txtHouseName.Clear();
            txtAddress.Clear();
            numBudget.Value = 0;
            txtMeterSerial.Clear();
            numMeterReading.Value = 0;
            
            if (cmbTariffType.Items.Count > 0)
                cmbTariffType.SelectedIndex = 0;

            rdoDaily.Checked = true;
            
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
            txtMeterSerial.Enabled = true;
        }

        private void dgvHouses_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHouses.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow row = dgvHouses.SelectedRows[0];
                    _selectedHouseId = Convert.ToInt32(row.Cells["id"].Value);

                    var house = _houseService.GetHouseById(_selectedHouseId);
                    if (house != null)
                    {
                        txtHouseName.Text = house.Name;
                        txtAddress.Text = house.Address;
                        numBudget.Value = house.MonthlyBudget;
                        
                        if (house.TariffTypeId.HasValue)
                            cmbTariffType.SelectedValue = house.TariffTypeId.Value;

                        if (house.SchedulerMode == "MONTHLY")
                            rdoMonthly.Checked = true;
                        else
                            rdoDaily.Checked = true;

                        // Load Meter info
                        var meter = _meterRepo.GetMeterByHouseId(_selectedHouseId);
                        if (meter != null)
                        {
                            txtMeterSerial.Text = meter.MeterSerial;
                            numMeterReading.Value = meter.CurrentReading;
                            txtMeterSerial.Enabled = false; // Meter serial shouldn't be edited easily
                        }
                        else
                        {
                            txtMeterSerial.Clear();
                            numMeterReading.Value = 0;
                            txtMeterSerial.Enabled = true;
                        }

                        btnUpdate.Enabled = true;
                        btnDelete.Enabled = true;
                        btnAdd.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error selecting house: {ex.Message}");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtHouseName.Text.Trim();
            string address = txtAddress.Text.Trim();
            decimal budget = numBudget.Value;
            int? tariffTypeId = cmbTariffType.SelectedValue as int?;
            string schedulerMode = rdoDaily.Checked ? "DAILY" : "MONTHLY";

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a house name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var house = new House
            {
                UserId = _userId,
                Name = name,
                Address = address,
                MonthlyBudget = budget,
                TariffTypeId = tariffTypeId,
                SchedulerMode = schedulerMode,
                CreatedAt = DateTime.Now
            };

            try
            {
                // Create House
                bool success = _houseService.AddHouse(house);
                if (success)
                {
                    // Fetch created house to get ID
                    var houses = _houseService.GetUserHouses(_userId);
                    if (houses.Count > 0)
                    {
                        int houseId = houses[0].Id; // Since it's sorted DESC, the newest is first
                        
                        // Create Meter if serial provided
                        string meterSerial = txtMeterSerial.Text.Trim();
                        if (!string.IsNullOrEmpty(meterSerial))
                        {
                            var meter = new Meter
                            {
                                HouseId = houseId,
                                MeterSerial = meterSerial,
                                CurrentReading = numMeterReading.Value,
                                CreatedAt = DateTime.Now
                            };
                            _meterRepo.CreateMeter(meter);

                            // Update House table with meter number as well
                            house.Id = houseId;
                            house.MeterNumber = meterSerial;
                            _houseService.UpdateHouse(house);
                        }
                    }

                    MessageBox.Show("House added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHouses();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Failed to add house.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding house: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedHouseId == -1) return;

            string name = txtHouseName.Text.Trim();
            string address = txtAddress.Text.Trim();
            decimal budget = numBudget.Value;
            int? tariffTypeId = cmbTariffType.SelectedValue as int?;
            string schedulerMode = rdoDaily.Checked ? "DAILY" : "MONTHLY";

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a house name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var house = _houseService.GetHouseById(_selectedHouseId);
                if (house != null)
                {
                    house.Name = name;
                    house.Address = address;
                    house.MonthlyBudget = budget;
                    house.TariffTypeId = tariffTypeId;
                    house.SchedulerMode = schedulerMode;

                    // Handle Meter Serial update
                    string meterSerial = txtMeterSerial.Text.Trim();
                    if (!string.IsNullOrEmpty(meterSerial))
                    {
                        var meter = _meterRepo.GetMeterByHouseId(_selectedHouseId);
                        if (meter != null)
                        {
                            meter.CurrentReading = numMeterReading.Value;
                            _meterRepo.UpdateMeter(meter);
                        }
                        else
                        {
                            var newMeter = new Meter
                            {
                                HouseId = _selectedHouseId,
                                MeterSerial = meterSerial,
                                CurrentReading = numMeterReading.Value,
                                CreatedAt = DateTime.Now
                            };
                            _meterRepo.CreateMeter(newMeter);
                        }
                        house.MeterNumber = meterSerial;
                    }

                    bool success = _houseService.UpdateHouse(house);
                    if (success)
                    {
                        MessageBox.Show("House updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHouses();
                        ResetForm();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update house.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating house: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedHouseId == -1) return;

            var result = MessageBox.Show("Are you sure you want to delete this house? All associated meters, appliances, logs, and alerts will be deleted permanently.", 
                                         "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _houseService.DeleteHouse(_selectedHouseId);
                    if (success)
                    {
                        MessageBox.Show("House deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHouses();
                        ResetForm();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete house.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting house: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
