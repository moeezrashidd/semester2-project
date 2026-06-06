namespace SmartEnergyApp
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnManageAppliances = new System.Windows.Forms.Button();
            this.btnLogUsage = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnManageHouses = new System.Windows.Forms.Button();
            this.btnRecommendations = new System.Windows.Forms.Button();
            this.btnSchedulerSettings = new System.Windows.Forms.Button();
            this.cmbHouseFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterHouse = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelUnits = new System.Windows.Forms.Panel();
            this.lblTotalUnits = new System.Windows.Forms.Label();
            this.lblTotalUnitsTitle = new System.Windows.Forms.Label();
            this.panelBill = new System.Windows.Forms.Panel();
            this.lblEstimatedBill = new System.Windows.Forms.Label();
            this.lblEstimatedBillTitle = new System.Windows.Forms.Label();
            this.panelAppliances = new System.Windows.Forms.Panel();
            this.lblApplianceCount = new System.Windows.Forms.Label();
            this.lblApplianceCountTitle = new System.Windows.Forms.Label();
            this.lblLastUpdated = new System.Windows.Forms.Label();
            this.lblAlert = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.chartAppliances = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelUnits.SuspendLayout();
            this.panelBill.SuspendLayout();
            this.panelAppliances.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAppliances)).BeginInit();
            this.SuspendLayout();
            // 
            // btnManageAppliances
            // 
            this.btnManageAppliances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.btnManageAppliances.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageAppliances.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManageAppliances.ForeColor = System.Drawing.Color.White;
            this.btnManageAppliances.Location = new System.Drawing.Point(915, 80);
            this.btnManageAppliances.Name = "btnManageAppliances";
            this.btnManageAppliances.Size = new System.Drawing.Size(150, 30);
            this.btnManageAppliances.TabIndex = 8;
            this.btnManageAppliances.Text = "Manage Appliances";
            this.btnManageAppliances.UseVisualStyleBackColor = false;
            this.btnManageAppliances.Click += new System.EventHandler(this.btnManageAppliances_Click);
            // 
            // btnLogUsage
            // 
            this.btnLogUsage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.btnLogUsage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogUsage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogUsage.ForeColor = System.Drawing.Color.White;
            this.btnLogUsage.Location = new System.Drawing.Point(915, 134);
            this.btnLogUsage.Name = "btnLogUsage";
            this.btnLogUsage.Size = new System.Drawing.Size(150, 30);
            this.btnLogUsage.TabIndex = 9;
            this.btnLogUsage.Text = "Log Usage";
            this.btnLogUsage.UseVisualStyleBackColor = false;
            this.btnLogUsage.Click += new System.EventHandler(this.btnLogUsage_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(915, 186);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(150, 30);
            this.btnReports.TabIndex = 10;
            this.btnReports.Text = "Monthly Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnManageHouses
            // 
            this.btnManageHouses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.btnManageHouses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageHouses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManageHouses.ForeColor = System.Drawing.Color.White;
            this.btnManageHouses.Location = new System.Drawing.Point(915, 238);
            this.btnManageHouses.Name = "btnManageHouses";
            this.btnManageHouses.Size = new System.Drawing.Size(150, 30);
            this.btnManageHouses.TabIndex = 11;
            this.btnManageHouses.Text = "Manage Houses";
            this.btnManageHouses.UseVisualStyleBackColor = false;
            this.btnManageHouses.Click += new System.EventHandler(this.btnManageHouses_Click);
            // 
            // btnRecommendations
            // 
            this.btnRecommendations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.btnRecommendations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecommendations.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRecommendations.ForeColor = System.Drawing.Color.White;
            this.btnRecommendations.Location = new System.Drawing.Point(915, 290);
            this.btnRecommendations.Name = "btnRecommendations";
            this.btnRecommendations.Size = new System.Drawing.Size(150, 30);
            this.btnRecommendations.TabIndex = 12;
            this.btnRecommendations.Text = "Recommendations";
            this.btnRecommendations.UseVisualStyleBackColor = false;
            this.btnRecommendations.Click += new System.EventHandler(this.btnRecommendations_Click);
            // 
            // btnSchedulerSettings
            // 
            this.btnSchedulerSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.btnSchedulerSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedulerSettings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSchedulerSettings.ForeColor = System.Drawing.Color.White;
            this.btnSchedulerSettings.Location = new System.Drawing.Point(915, 342);
            this.btnSchedulerSettings.Name = "btnSchedulerSettings";
            this.btnSchedulerSettings.Size = new System.Drawing.Size(150, 30);
            this.btnSchedulerSettings.TabIndex = 13;
            this.btnSchedulerSettings.Text = "Scheduler Settings";
            this.btnSchedulerSettings.UseVisualStyleBackColor = false;
            this.btnSchedulerSettings.Click += new System.EventHandler(this.btnSchedulerSettings_Click);
            // 
            // cmbHouseFilter
            // 
            this.cmbHouseFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHouseFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHouseFilter.FormattingEnabled = true;
            this.cmbHouseFilter.Location = new System.Drawing.Point(300, 26);
            this.cmbHouseFilter.Name = "cmbHouseFilter";
            this.cmbHouseFilter.Size = new System.Drawing.Size(180, 25);
            this.cmbHouseFilter.TabIndex = 14;
            this.cmbHouseFilter.SelectedIndexChanged += new System.EventHandler(this.cmbHouseFilter_SelectedIndexChanged);
            // 
            // lblFilterHouse
            // 
            this.lblFilterHouse.AutoSize = true;
            this.lblFilterHouse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilterHouse.ForeColor = System.Drawing.Color.White;
            this.lblFilterHouse.Location = new System.Drawing.Point(300, 8);
            this.lblFilterHouse.Name = "lblFilterHouse";
            this.lblFilterHouse.Size = new System.Drawing.Size(73, 15);
            this.lblFilterHouse.TabIndex = 15;
            this.lblFilterHouse.Text = "Filter House:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(252, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Energy Dashboard";
            // 
            // panelUnits
            // 
            this.panelUnits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelUnits.Controls.Add(this.lblTotalUnits);
            this.panelUnits.Controls.Add(this.lblTotalUnitsTitle);
            this.panelUnits.Location = new System.Drawing.Point(37, 80);
            this.panelUnits.Name = "panelUnits";
            this.panelUnits.Size = new System.Drawing.Size(200, 100);
            this.panelUnits.TabIndex = 1;
            // 
            // lblTotalUnits
            // 
            this.lblTotalUnits.AutoSize = true;
            this.lblTotalUnits.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblTotalUnits.Location = new System.Drawing.Point(15, 45);
            this.lblTotalUnits.Name = "lblTotalUnits";
            this.lblTotalUnits.Size = new System.Drawing.Size(98, 37);
            this.lblTotalUnits.TabIndex = 1;
            this.lblTotalUnits.Text = "0 kWh";
            // 
            // lblTotalUnitsTitle
            // 
            this.lblTotalUnitsTitle.AutoSize = true;
            this.lblTotalUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTotalUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblTotalUnitsTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            this.lblTotalUnitsTitle.Size = new System.Drawing.Size(82, 21);
            this.lblTotalUnitsTitle.TabIndex = 0;
            this.lblTotalUnitsTitle.Text = "Total Units";
            // 
            // panelBill
            // 
            this.panelBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelBill.Controls.Add(this.lblEstimatedBill);
            this.panelBill.Controls.Add(this.lblEstimatedBillTitle);
            this.panelBill.Location = new System.Drawing.Point(260, 80);
            this.panelBill.Name = "panelBill";
            this.panelBill.Size = new System.Drawing.Size(200, 100);
            this.panelBill.TabIndex = 2;
            // 
            // lblEstimatedBill
            // 
            this.lblEstimatedBill.AutoSize = true;
            this.lblEstimatedBill.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblEstimatedBill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblEstimatedBill.Location = new System.Drawing.Point(15, 45);
            this.lblEstimatedBill.Name = "lblEstimatedBill";
            this.lblEstimatedBill.Size = new System.Drawing.Size(56, 37);
            this.lblEstimatedBill.TabIndex = 1;
            this.lblEstimatedBill.Text = ".00";
            // 
            // lblEstimatedBillTitle
            // 
            this.lblEstimatedBillTitle.AutoSize = true;
            this.lblEstimatedBillTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblEstimatedBillTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblEstimatedBillTitle.Location = new System.Drawing.Point(15, 15);
            this.lblEstimatedBillTitle.Name = "lblEstimatedBillTitle";
            this.lblEstimatedBillTitle.Size = new System.Drawing.Size(103, 21);
            this.lblEstimatedBillTitle.TabIndex = 0;
            this.lblEstimatedBillTitle.Text = "Estimated Bill";
            // 
            // panelAppliances
            // 
            this.panelAppliances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelAppliances.Controls.Add(this.lblApplianceCount);
            this.panelAppliances.Controls.Add(this.lblApplianceCountTitle);
            this.panelAppliances.Location = new System.Drawing.Point(483, 80);
            this.panelAppliances.Name = "panelAppliances";
            this.panelAppliances.Size = new System.Drawing.Size(200, 100);
            this.panelAppliances.TabIndex = 3;
            this.panelAppliances.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAppliances_Paint);
            // 
            // lblApplianceCount
            // 
            this.lblApplianceCount.AutoSize = true;
            this.lblApplianceCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblApplianceCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblApplianceCount.Location = new System.Drawing.Point(15, 45);
            this.lblApplianceCount.Name = "lblApplianceCount";
            this.lblApplianceCount.Size = new System.Drawing.Size(33, 37);
            this.lblApplianceCount.TabIndex = 1;
            this.lblApplianceCount.Text = "0";
            // 
            // lblApplianceCountTitle
            // 
            this.lblApplianceCountTitle.AutoSize = true;
            this.lblApplianceCountTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblApplianceCountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblApplianceCountTitle.Location = new System.Drawing.Point(15, 15);
            this.lblApplianceCountTitle.Name = "lblApplianceCountTitle";
            this.lblApplianceCountTitle.Size = new System.Drawing.Size(85, 21);
            this.lblApplianceCountTitle.TabIndex = 0;
            this.lblApplianceCountTitle.Text = "Appliances";
            // 
            // lblLastUpdated
            // 
            this.lblLastUpdated.AutoSize = true;
            this.lblLastUpdated.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLastUpdated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblLastUpdated.Location = new System.Drawing.Point(540, 35);
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.Size = new System.Drawing.Size(140, 19);
            this.lblLastUpdated.TabIndex = 4;
            this.lblLastUpdated.Text = "Last Updated: --:--:--";
            // 
            // lblAlert
            // 
            this.lblAlert.AutoSize = true;
            this.lblAlert.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAlert.ForeColor = System.Drawing.Color.LightGreen;
            this.lblAlert.Location = new System.Drawing.Point(34, 195);
            this.lblAlert.Name = "lblAlert";
            this.lblAlert.Size = new System.Drawing.Size(119, 21);
            this.lblAlert.TabIndex = 5;
            this.lblAlert.Text = "Usage Normal";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(915, 235);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 30);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // chartAppliances
            // 
            this.chartAppliances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            chartArea1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            chartArea1.Name = "ChartArea1";
            this.chartAppliances.ChartAreas.Add(chartArea1);
            legend1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            legend1.ForeColor = System.Drawing.Color.White;
            legend1.Name = "Legend1";
            this.chartAppliances.Legends.Add(legend1);
            this.chartAppliances.Location = new System.Drawing.Point(38, 235);
            this.chartAppliances.Name = "chartAppliances";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Consumption";
            this.chartAppliances.Series.Add(series1);
            this.chartAppliances.Size = new System.Drawing.Size(646, 230);
            this.chartAppliances.TabIndex = 7;
            this.chartAppliances.Text = "chart1";
            this.chartAppliances.Click += new System.EventHandler(this.chartAppliances_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(47)))));
            this.ClientSize = new System.Drawing.Size(1273, 580);
            this.Controls.Add(this.lblFilterHouse);
            this.Controls.Add(this.cmbHouseFilter);
            this.Controls.Add(this.btnSchedulerSettings);
            this.Controls.Add(this.btnRecommendations);
            this.Controls.Add(this.btnManageHouses);
            this.Controls.Add(this.btnManageAppliances);
            this.Controls.Add(this.btnLogUsage);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.chartAppliances);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblAlert);
            this.Controls.Add(this.lblLastUpdated);
            this.Controls.Add(this.panelAppliances);
            this.Controls.Add(this.panelBill);
            this.Controls.Add(this.panelUnits);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartEnergyApp - Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panelUnits.ResumeLayout(false);
            this.panelUnits.PerformLayout();
            this.panelBill.ResumeLayout(false);
            this.panelBill.PerformLayout();
            this.panelAppliances.ResumeLayout(false);
            this.panelAppliances.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAppliances)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelUnits;
        private System.Windows.Forms.Label lblTotalUnitsTitle;
        private System.Windows.Forms.Label lblTotalUnits;
        private System.Windows.Forms.Panel panelBill;
        private System.Windows.Forms.Label lblEstimatedBillTitle;
        private System.Windows.Forms.Label lblEstimatedBill;
        private System.Windows.Forms.Panel panelAppliances;
        private System.Windows.Forms.Label lblApplianceCountTitle;
        private System.Windows.Forms.Label lblApplianceCount;
        private System.Windows.Forms.Label lblLastUpdated;
        private System.Windows.Forms.Label lblAlert;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnManageAppliances;
        private System.Windows.Forms.Button btnLogUsage;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnManageHouses;
        private System.Windows.Forms.Button btnRecommendations;
        private System.Windows.Forms.Button btnSchedulerSettings;
        private System.Windows.Forms.ComboBox cmbHouseFilter;
        private System.Windows.Forms.Label lblFilterHouse;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAppliances;
    }
}
