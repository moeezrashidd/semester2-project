using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Utils;

namespace SmartEnergyApp
{
    public partial class ReportsForm : Form
    {
        private int _userId;

        public ReportsForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadMonths();
        }

        private void LoadMonths()
        {
            cmbMonths.Items.Clear();
            for (int i = 0; i < 6; i++)
            {
                DateTime d = DateTime.Now.AddMonths(-i);
                cmbMonths.Items.Add(d.ToString("MMMM yyyy"));
            }
            if (cmbMonths.Items.Count > 0)
            {
                cmbMonths.SelectedIndex = 0;
            }
        }

        private void cmbMonths_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMonths.SelectedItem != null)
            {
                string selected = cmbMonths.SelectedItem.ToString();
                DateTime parsed = DateTime.Parse(selected);
                int month = parsed.Month;
                int year = parsed.Year;

                LoadReportData(month, year);
            }
        }

        private void LoadReportData(int month, int year)
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // Load DataGridView for appliance-wise usage
                    string queryApp = @"
                        SELECT a.Name AS 'Appliance', 
                               SUM(ul.HoursUsed) AS 'Total Hours', 
                               SUM(ul.UnitsConsumed) AS 'Total Units (kWh)'
                        FROM UsageLogs ul
                        JOIN appliances a ON ul.appliances_idappliances = a.idappliances
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId 
                          AND MONTH(ul.UsageDate) = @month 
                          AND YEAR(ul.UsageDate) = @year
                        GROUP BY a.Name";

                    using (MySqlCommand cmdApp = new MySqlCommand(queryApp, conn))
                    {
                        cmdApp.Parameters.AddWithValue("@userId", _userId);
                        cmdApp.Parameters.AddWithValue("@month", month);
                        cmdApp.Parameters.AddWithValue("@year", year);
                        
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmdApp))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvReport.DataSource = dt;
                        }
                    }

                    // Calculate Total Units and Estimated Bill dynamically
                    decimal totalUnits = 0;
                    string queryTotal = @"
                        SELECT SUM(ul.UnitsConsumed) 
                        FROM UsageLogs ul
                        JOIN appliances a ON ul.appliances_idappliances = a.idappliances
                        JOIN Houses h ON a.Houses_idHouses = h.idHouses
                        WHERE h.User_idUser = @userId AND MONTH(ul.UsageDate) = @month AND YEAR(ul.UsageDate) = @year";
                    using (MySqlCommand cmdTotal = new MySqlCommand(queryTotal, conn))
                    {
                        cmdTotal.Parameters.AddWithValue("@userId", _userId);
                        cmdTotal.Parameters.AddWithValue("@month", month);
                        cmdTotal.Parameters.AddWithValue("@year", year);
                        
                        object res = cmdTotal.ExecuteScalar();
                        if (res != DBNull.Value && res != null)
                        {
                            totalUnits = Convert.ToDecimal(res);
                        }
                    }

                    decimal estimatedBill = TariffCalculator.CalculateBill(totalUnits);

                    lblTotalUnits.Text = totalUnits.ToString("0.##") + " kWh";
                    lblEstimatedBill.Text = "Rs. " + estimatedBill.ToString("0.##");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = "MonthlyReport_" + cmbMonths.SelectedItem.ToString().Replace(" ", "_") + ".csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                        {
                            // Headers
                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                sw.Write(dgvReport.Columns[i].HeaderText);
                                if (i < dgvReport.Columns.Count - 1) sw.Write(",");
                            }
                            sw.WriteLine();

                            // Rows
                            foreach (DataGridViewRow row in dgvReport.Rows)
                            {
                                for (int i = 0; i < dgvReport.Columns.Count; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString());
                                    if (i < dgvReport.Columns.Count - 1) sw.Write(",");
                                }
                                sw.WriteLine();
                            }

                            // Summary
                            sw.WriteLine();
                            sw.WriteLine($"Total Units:,{lblTotalUnits.Text.Replace(" kWh", "")}");
                            sw.WriteLine($"Estimated Bill:,{lblEstimatedBill.Text.Replace("Rs. ", "")}");
                        }
                        MessageBox.Show("Report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
