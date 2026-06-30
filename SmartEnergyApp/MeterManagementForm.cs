using System;
using System.Drawing;
using System.Windows.Forms;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp
{
    public partial class MeterManagementForm : Form
    {
        private readonly MeterRepository _meterRepo;
        private readonly int _houseId;
        private Meter _currentMeter;

        public MeterManagementForm(int houseId)
        {
            InitializeComponent();
            _houseId = houseId;
            _meterRepo = new MeterRepository();
        }

        private void MeterManagementForm_Load(object sender, EventArgs e)
        {
            StyleControls();
            LoadMeterInfo();
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ForeColor = Color.FromArgb(31, 41, 55);
        }

        private void LoadMeterInfo()
        {
            try
            {
                _currentMeter = _meterRepo.GetMeterByHouseId(_houseId);
                if (_currentMeter != null)
                {
                    txtMeterSerial.Text = _currentMeter.MeterSerial;
                    numReading.Value = _currentMeter.CurrentReading;
                    txtMeterSerial.Enabled = false; // Cannot change serial after creation
                    btnDelete.Enabled = true;
                }
                else
                {
                    txtMeterSerial.Clear();
                    numReading.Value = 0;
                    txtMeterSerial.Enabled = true;
                    btnDelete.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading meter info: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string serial = txtMeterSerial.Text.Trim();
            decimal reading = numReading.Value;

            if (string.IsNullOrEmpty(serial))
            {
                MessageBox.Show("Please enter a meter serial number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_currentMeter != null)
                {
                    _currentMeter.CurrentReading = reading;
                    bool success = _meterRepo.UpdateMeter(_currentMeter);
                    if (success)
                    {
                        MessageBox.Show("Meter updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update meter.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    var meter = new Meter
                    {
                        HouseId = _houseId,
                        MeterSerial = serial,
                        CurrentReading = reading,
                        CreatedAt = DateTime.Now
                    };
                    int id = _meterRepo.CreateMeter(meter);
                    if (id > 0)
                    {
                        MessageBox.Show("Meter created and assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to create meter.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving meter: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentMeter == null) return;

            var result = MessageBox.Show("Are you sure you want to delete this meter?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _meterRepo.DeleteMeter(_currentMeter.Id);
                    if (success)
                    {
                        MessageBox.Show("Meter deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete meter.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting meter: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
