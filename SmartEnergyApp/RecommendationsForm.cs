using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;
using SmartEnergyApp.Services;

namespace SmartEnergyApp
{
    public partial class RecommendationsForm : Form
    {
        private readonly RecommendationService _recService;
        private readonly HouseService _houseService;
        private readonly BillingRepository _billingRepo;
        private readonly int _userId;
        private List<House> _houses;

        public RecommendationsForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _recService = new RecommendationService();
            _houseService = new HouseService();
            _billingRepo = new BillingRepository();
        }

        private void RecommendationsForm_Load(object sender, EventArgs e)
        {
            StyleControls();
            LoadHouses();
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ForeColor = Color.FromArgb(31, 41, 55);
            dgvRecommendations.BackgroundColor = Color.White;
            dgvRecommendations.ForeColor = Color.Black;
            dgvRecommendations.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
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
                    btnGenerate.Enabled = false;
                    btnImplement.Enabled = false;
                    btnDelete.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading houses: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbHouses_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecommendations();
        }

        private void LoadRecommendations()
        {
            if (cmbHouses.SelectedValue is int houseId)
            {
                try
                {
                    var list = _recService.GetHouseRecommendations(houseId);
                    dgvRecommendations.DataSource = list;

                    // Clean columns
                    if (dgvRecommendations.Columns.Contains("Id")) dgvRecommendations.Columns["Id"].Visible = false;
                    if (dgvRecommendations.Columns.Contains("UserId")) dgvRecommendations.Columns["UserId"].Visible = false;
                    if (dgvRecommendations.Columns.Contains("HouseId")) dgvRecommendations.Columns["HouseId"].Visible = false;
                    
                    if (dgvRecommendations.Columns.Contains("RecommendationText"))
                    {
                        dgvRecommendations.Columns["RecommendationText"].HeaderText = "Recommendation";
                        dgvRecommendations.Columns["RecommendationText"].Width = 320;
                    }
                    if (dgvRecommendations.Columns.Contains("PotentialSavings"))
                    {
                        dgvRecommendations.Columns["PotentialSavings"].HeaderText = "Est. Savings (Rs.)";
                        dgvRecommendations.Columns["PotentialSavings"].Width = 120;
                    }
                    if (dgvRecommendations.Columns.Contains("Priority"))
                    {
                        dgvRecommendations.Columns["Priority"].HeaderText = "Priority";
                        dgvRecommendations.Columns["Priority"].Width = 80;
                    }
                    if (dgvRecommendations.Columns.Contains("IsImplemented"))
                    {
                        dgvRecommendations.Columns["IsImplemented"].HeaderText = "Implemented";
                        dgvRecommendations.Columns["IsImplemented"].Width = 90;
                    }
                    if (dgvRecommendations.Columns.Contains("CreatedAt"))
                    {
                        dgvRecommendations.Columns["CreatedAt"].HeaderText = "Created At";
                        dgvRecommendations.Columns["CreatedAt"].Width = 110;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading recommendations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbHouses.SelectedValue is int houseId)
            {
                try
                {
                    decimal totalKwh = _billingRepo.GetCurrentMonthCumulativeKwh(houseId);
                    
                    // Generate new recommendations based on consumption and save to database
                    var list = _recService.GenerateAndSaveRecommendations(_userId, houseId, totalKwh);
                    
                    LoadRecommendations();
                    MessageBox.Show("Recommendations generated successfully for this house!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error generating recommendations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnImplement_Click(object sender, EventArgs e)
        {
            if (dgvRecommendations.SelectedRows.Count > 0)
            {
                try
                {
                    var rec = dgvRecommendations.SelectedRows[0].DataBoundItem as Recommendation;
                    if (rec != null)
                    {
                        _recService.MarkRecommendationAsImplemented(rec.Id);
                        LoadRecommendations();
                        MessageBox.Show("Recommendation marked as implemented!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error implementing recommendation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a recommendation from the list.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRecommendations.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to delete this recommendation?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var rec = dgvRecommendations.SelectedRows[0].DataBoundItem as Recommendation;
                        if (rec != null)
                        {
                            _recService.DeleteRecommendation(rec.Id);
                            LoadRecommendations();
                            MessageBox.Show("Recommendation deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting recommendation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a recommendation to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
