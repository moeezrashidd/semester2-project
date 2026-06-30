using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmartEnergyApp.Models;
using SmartEnergyApp.Services;

namespace SmartEnergyApp
{
    public partial class SchedulerSettingsForm : Form
    {
        private readonly HouseService _houseService;
        private readonly UsageSchedulerService _schedulerService;
        private readonly int _userId;
        private List<House> _houses;

        public SchedulerSettingsForm(int userId, UsageSchedulerService schedulerService)
        {
            InitializeComponent();
            _userId = userId;
            _schedulerService = schedulerService;
            _houseService = new HouseService();
        }

        private void SchedulerSettingsForm_Load(object sender, EventArgs e)
        {
            StyleControls();
            LoadHouses();
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ForeColor = Color.FromArgb(31, 41, 55);
        }

        private void LoadHouses()
        {
            try
            {
                _houses = _houseService.GetUserHouses(_userId);
                cmbHouses.DataSource = _houses;
                cmbHouses.DisplayMember = "Name";
                cmbHouses.ValueMember = "Id";

                if (_houses.Count == 0)
                {
                    lblStatus.Text = "Status: No houses found. Please add a house first.";
                    btnSave.Enabled = false;
                    btnRunNow.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading houses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbHouses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbHouses.SelectedItem is House house)
            {
                if (house.SchedulerMode == "MONTHLY")
                {
                    rdoMonthly.Checked = true;
                }
                else
                {
                    rdoDaily.Checked = true;
                }

                UpdateStatusLabel(house);
            }
        }

        private void UpdateStatusLabel(House house)
        {
            if (house.SchedulerMode == "MONTHLY")
            {
                lblStatus.Text = $"Status: Scheduled to generate logs monthly (on the 1st day).";
            }
            else
            {
                lblStatus.Text = $"Status: Scheduled to generate logs daily (at 11:59 PM).";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbHouses.SelectedItem is House house)
            {
                string mode = rdoDaily.Checked ? "DAILY" : "MONTHLY";
                try
                {
                    bool success = _houseService.UpdateSchedulerMode(house.Id, mode);
                    if (success)
                    {
                        house.SchedulerMode = mode;
                        UpdateStatusLabel(house);
                        MessageBox.Show("Scheduler settings saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to save scheduler settings.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving scheduler settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnRunNow_Click(object sender, EventArgs e)
        {
            if (cmbHouses.SelectedItem is House house)
            {
                btnRunNow.Enabled = false;
                lblStatus.Text = "Running scheduler task... Please wait.";
                this.Cursor = Cursors.WaitCursor;

                try
                {
                    // Manually force scheduler run for selected mode
                    bool runDaily = rdoDaily.Checked;
                    bool runMonthly = rdoMonthly.Checked;

                    await _schedulerService.ProcessAllActiveSchedules(forceDaily: runDaily, forceMonthly: runMonthly);
                    
                    // Also run hourly billing calculation to update summaries/budget alerts
                    await _schedulerService.RunHourlyBillingRecalculation();

                    MessageBox.Show("Scheduler processed successfully! Logs added and bill summaries recalculated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error running scheduler: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                    btnRunNow.Enabled = true;
                    UpdateStatusLabel(house);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
