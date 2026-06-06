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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnHouses = new UIControls.RJButton();
            this.btnTariffs = new UIControls.RJButton();
            this.btnManageAppliances = new UIControls.RJButton();
            this.btnLogUsage = new UIControls.RJButton();
            this.btnReports = new UIControls.RJButton();
            this.btnLogout = new UIControls.RJButton();
            
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblLastUpdated = new System.Windows.Forms.Label();
            this.lblAlert = new System.Windows.Forms.Label();
            this.panelUnits = new UIControls.RJPanel();
            this.lblTotalUnits = new System.Windows.Forms.Label();
            this.lblTotalUnitsTitle = new System.Windows.Forms.Label();
            this.panelBill = new UIControls.RJPanel();
            this.lblEstimatedBill = new System.Windows.Forms.Label();
            this.lblEstimatedBillTitle = new System.Windows.Forms.Label();
            this.panelAppliances = new UIControls.RJPanel();
            this.lblApplianceCount = new System.Windows.Forms.Label();
            this.lblApplianceCountTitle = new System.Windows.Forms.Label();
            this.chartAppliances = new System.Windows.Forms.DataVisualization.Charting.Chart();
            
            this.panelSidebar.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelUnits.SuspendLayout();
            this.panelBill.SuspendLayout();
            this.panelAppliances.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAppliances)).BeginInit();
            this.SuspendLayout();
            
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.btnHouses);
            this.panelSidebar.Controls.Add(this.btnTariffs);
            this.panelSidebar.Controls.Add(this.btnManageAppliances);
            this.panelSidebar.Controls.Add(this.btnLogUsage);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(250, 650);
            this.panelSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblLogo.Location = new System.Drawing.Point(20, 30);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(200, 82);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Smart\nEnergy";
            // 
            // btnHouses
            // 
            this.btnHouses.BackColor = System.Drawing.Color.Transparent;
            this.btnHouses.BorderColor = System.Drawing.Color.Transparent;
            this.btnHouses.BorderRadius = 15;
            this.btnHouses.BorderSize = 0;
            this.btnHouses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHouses.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnHouses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(214)))), ((int)(((byte)(246)))));
            this.btnHouses.Location = new System.Drawing.Point(20, 150);
            this.btnHouses.Name = "btnHouses";
            this.btnHouses.Size = new System.Drawing.Size(210, 45);
            this.btnHouses.TabIndex = 1;
            this.btnHouses.Text = "My Houses";
            this.btnHouses.UseVisualStyleBackColor = false;
            this.btnHouses.Click += new System.EventHandler(this.btnHouses_Click);
            // 
            // btnManageAppliances
            // 
            this.btnManageAppliances.BackColor = System.Drawing.Color.Transparent;
            this.btnManageAppliances.BorderColor = System.Drawing.Color.Transparent;
            this.btnManageAppliances.BorderRadius = 15;
            this.btnManageAppliances.BorderSize = 0;
            this.btnManageAppliances.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageAppliances.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnManageAppliances.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(214)))), ((int)(((byte)(246)))));
            this.btnManageAppliances.Location = new System.Drawing.Point(20, 210);
            this.btnManageAppliances.Name = "btnManageAppliances";
            this.btnManageAppliances.Size = new System.Drawing.Size(210, 45);
            this.btnManageAppliances.TabIndex = 2;
            this.btnManageAppliances.Text = "Appliances";
            this.btnManageAppliances.UseVisualStyleBackColor = false;
            this.btnManageAppliances.Click += new System.EventHandler(this.btnManageAppliances_Click);
            // 
            // btnLogUsage
            // 
            this.btnLogUsage.BackColor = System.Drawing.Color.Transparent;
            this.btnLogUsage.BorderColor = System.Drawing.Color.Transparent;
            this.btnLogUsage.BorderRadius = 15;
            this.btnLogUsage.BorderSize = 0;
            this.btnLogUsage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogUsage.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogUsage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(214)))), ((int)(((byte)(246)))));
            this.btnLogUsage.Location = new System.Drawing.Point(20, 270);
            this.btnLogUsage.Name = "btnLogUsage";
            this.btnLogUsage.Size = new System.Drawing.Size(210, 45);
            this.btnLogUsage.TabIndex = 3;
            this.btnLogUsage.Text = "Log Usage";
            this.btnLogUsage.UseVisualStyleBackColor = false;
            this.btnLogUsage.Click += new System.EventHandler(this.btnLogUsage_Click);
            // 
            // btnTariffs
            // 
            this.btnTariffs.BackColor = System.Drawing.Color.Transparent;
            this.btnTariffs.BorderColor = System.Drawing.Color.Transparent;
            this.btnTariffs.BorderRadius = 15;
            this.btnTariffs.BorderSize = 0;
            this.btnTariffs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTariffs.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnTariffs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(214)))), ((int)(((byte)(246)))));
            this.btnTariffs.Location = new System.Drawing.Point(20, 330);
            this.btnTariffs.Name = "btnTariffs";
            this.btnTariffs.Size = new System.Drawing.Size(210, 45);
            this.btnTariffs.TabIndex = 4;
            this.btnTariffs.Text = "Tariff Rates";
            this.btnTariffs.UseVisualStyleBackColor = false;
            this.btnTariffs.Click += new System.EventHandler(this.btnTariffs_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.Transparent;
            this.btnReports.BorderColor = System.Drawing.Color.Transparent;
            this.btnReports.BorderRadius = 15;
            this.btnReports.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(214)))), ((int)(((byte)(246)))));
            this.btnReports.Location = new System.Drawing.Point(20, 390);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(210, 45);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnLogout.BorderColor = System.Drawing.Color.Transparent;
            this.btnLogout.BorderRadius = 15;
            this.btnLogout.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(20, 580);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(210, 45);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(250, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1000, 650);
            this.panelContent.TabIndex = 1;
            this.panelContent.Controls.Add(this.lblTitle);
            this.panelContent.Controls.Add(this.lblLastUpdated);
            this.panelContent.Controls.Add(this.lblAlert);
            this.panelContent.Controls.Add(this.panelUnits);
            this.panelContent.Controls.Add(this.panelBill);
            this.panelContent.Controls.Add(this.panelAppliances);
            this.panelContent.Controls.Add(this.chartAppliances);
            this.panelContent.Controls.Add(this.panelInsights);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(183, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // lblLastUpdated
            // 
            this.lblLastUpdated.AutoSize = true;
            this.lblLastUpdated.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblLastUpdated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblLastUpdated.Location = new System.Drawing.Point(750, 45);
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.Size = new System.Drawing.Size(161, 21);
            this.lblLastUpdated.TabIndex = 1;
            this.lblLastUpdated.Text = "Last Updated: --:--:--";
            // 
            // lblAlert
            // 
            this.lblAlert.AutoSize = true;
            this.lblAlert.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAlert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblAlert.Location = new System.Drawing.Point(35, 270);
            this.lblAlert.Name = "lblAlert";
            this.lblAlert.Size = new System.Drawing.Size(135, 25);
            this.lblAlert.TabIndex = 2;
            this.lblAlert.Text = "Usage Normal";
            // 
            // panelUnits
            // 
            this.panelUnits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelUnits.BorderRadius = 20;
            this.panelUnits.Controls.Add(this.lblTotalUnits);
            this.panelUnits.Controls.Add(this.lblTotalUnitsTitle);
            this.panelUnits.Location = new System.Drawing.Point(40, 110);
            this.panelUnits.Name = "panelUnits";
            this.panelUnits.Size = new System.Drawing.Size(280, 140);
            this.panelUnits.TabIndex = 3;
            // 
            // lblTotalUnitsTitle
            // 
            this.lblTotalUnitsTitle.AutoSize = true;
            this.lblTotalUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTotalUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblTotalUnitsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            this.lblTotalUnitsTitle.Size = new System.Drawing.Size(100, 25);
            this.lblTotalUnitsTitle.TabIndex = 0;
            this.lblTotalUnitsTitle.Text = "Total Units";
            // 
            // lblTotalUnits
            // 
            this.lblTotalUnits.AutoSize = true;
            this.lblTotalUnits.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblTotalUnits.Location = new System.Drawing.Point(20, 60);
            this.lblTotalUnits.Name = "lblTotalUnits";
            this.lblTotalUnits.Size = new System.Drawing.Size(135, 51);
            this.lblTotalUnits.TabIndex = 1;
            this.lblTotalUnits.Text = "0 kWh";
            // 
            // panelBill
            // 
            this.panelBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelBill.BorderRadius = 20;
            this.panelBill.Controls.Add(this.lblEstimatedBill);
            this.panelBill.Controls.Add(this.lblEstimatedBillTitle);
            this.panelBill.Location = new System.Drawing.Point(340, 110);
            this.panelBill.Name = "panelBill";
            this.panelBill.Size = new System.Drawing.Size(280, 140);
            this.panelBill.TabIndex = 4;
            // 
            // lblEstimatedBillTitle
            // 
            this.lblEstimatedBillTitle.AutoSize = true;
            this.lblEstimatedBillTitle.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblEstimatedBillTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblEstimatedBillTitle.Location = new System.Drawing.Point(20, 20);
            this.lblEstimatedBillTitle.Name = "lblEstimatedBillTitle";
            this.lblEstimatedBillTitle.Size = new System.Drawing.Size(126, 25);
            this.lblEstimatedBillTitle.TabIndex = 0;
            this.lblEstimatedBillTitle.Text = "Estimated Bill";
            // 
            // lblEstimatedBill
            // 
            this.lblEstimatedBill.AutoSize = true;
            this.lblEstimatedBill.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblEstimatedBill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblEstimatedBill.Location = new System.Drawing.Point(20, 60);
            this.lblEstimatedBill.Name = "lblEstimatedBill";
            this.lblEstimatedBill.Size = new System.Drawing.Size(96, 51);
            this.lblEstimatedBill.TabIndex = 1;
            this.lblEstimatedBill.Text = "Rs. 0";
            // 
            // panelAppliances
            // 
            this.panelAppliances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelAppliances.BorderRadius = 20;
            this.panelAppliances.Controls.Add(this.lblApplianceCount);
            this.panelAppliances.Controls.Add(this.lblApplianceCountTitle);
            this.panelAppliances.Location = new System.Drawing.Point(640, 110);
            this.panelAppliances.Name = "panelAppliances";
            this.panelAppliances.Size = new System.Drawing.Size(280, 140);
            this.panelAppliances.TabIndex = 5;
            // 
            // lblApplianceCountTitle
            // 
            this.lblApplianceCountTitle.AutoSize = true;
            this.lblApplianceCountTitle.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblApplianceCountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblApplianceCountTitle.Location = new System.Drawing.Point(20, 20);
            this.lblApplianceCountTitle.Name = "lblApplianceCountTitle";
            this.lblApplianceCountTitle.Size = new System.Drawing.Size(103, 25);
            this.lblApplianceCountTitle.TabIndex = 0;
            this.lblApplianceCountTitle.Text = "Appliances";
            // 
            // lblApplianceCount
            // 
            this.lblApplianceCount.AutoSize = true;
            this.lblApplianceCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblApplianceCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblApplianceCount.Location = new System.Drawing.Point(20, 60);
            this.lblApplianceCount.Name = "lblApplianceCount";
            this.lblApplianceCount.Size = new System.Drawing.Size(44, 51);
            this.lblApplianceCount.TabIndex = 1;
            this.lblApplianceCount.Text = "0";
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
            this.chartAppliances.Location = new System.Drawing.Point(40, 310);
            this.chartAppliances.Name = "chartAppliances";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Consumption";
            this.chartAppliances.Series.Add(series1);
            this.chartAppliances.Size = new System.Drawing.Size(580, 300);
            this.chartAppliances.TabIndex = 6;
            this.chartAppliances.Text = "chart1";
            // 
            // panelInsights
            // 
            this.panelInsights = new UIControls.RJPanel();
            this.lblInsightsTitle = new System.Windows.Forms.Label();
            this.lblForecastTitle = new System.Windows.Forms.Label();
            this.lblForecastValue = new System.Windows.Forms.Label();
            this.lblRecTitle = new System.Windows.Forms.Label();
            this.lblRecValue = new System.Windows.Forms.Label();
            this.panelInsights.SuspendLayout();
            //
            this.panelInsights.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(42)))), ((int)(((byte)(69)))));
            this.panelInsights.BorderRadius = 20;
            this.panelInsights.Controls.Add(this.lblInsightsTitle);
            this.panelInsights.Controls.Add(this.lblForecastTitle);
            this.panelInsights.Controls.Add(this.lblForecastValue);
            this.panelInsights.Controls.Add(this.lblRecTitle);
            this.panelInsights.Controls.Add(this.lblRecValue);
            this.panelInsights.Location = new System.Drawing.Point(640, 310);
            this.panelInsights.Name = "panelInsights";
            this.panelInsights.Size = new System.Drawing.Size(280, 300);
            this.panelInsights.TabIndex = 7;
            // 
            // lblInsightsTitle
            // 
            this.lblInsightsTitle.AutoSize = true;
            this.lblInsightsTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblInsightsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblInsightsTitle.Location = new System.Drawing.Point(20, 15);
            this.lblInsightsTitle.Name = "lblInsightsTitle";
            this.lblInsightsTitle.Size = new System.Drawing.Size(167, 30);
            this.lblInsightsTitle.TabIndex = 0;
            this.lblInsightsTitle.Text = "Smart Insights";
            this.lblInsightsTitle.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblForecastTitle
            // 
            this.lblForecastTitle.AutoSize = true;
            this.lblForecastTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblForecastTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblForecastTitle.Location = new System.Drawing.Point(20, 60);
            this.lblForecastTitle.Name = "lblForecastTitle";
            this.lblForecastTitle.Size = new System.Drawing.Size(155, 19);
            this.lblForecastTitle.TabIndex = 1;
            this.lblForecastTitle.Text = "Next Month Forecast:";
            this.lblForecastTitle.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblForecastValue
            // 
            this.lblForecastValue.AutoSize = true;
            this.lblForecastValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblForecastValue.ForeColor = System.Drawing.Color.White;
            this.lblForecastValue.Location = new System.Drawing.Point(20, 85);
            this.lblForecastValue.Name = "lblForecastValue";
            this.lblForecastValue.Size = new System.Drawing.Size(220, 25);
            this.lblForecastValue.TabIndex = 2;
            this.lblForecastValue.Text = "Calculating forecast...";
            this.lblForecastValue.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblRecTitle
            // 
            this.lblRecTitle.AutoSize = true;
            this.lblRecTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(146)))), ((int)(((byte)(176)))));
            this.lblRecTitle.Location = new System.Drawing.Point(20, 130);
            this.lblRecTitle.Name = "lblRecTitle";
            this.lblRecTitle.Size = new System.Drawing.Size(147, 19);
            this.lblRecTitle.TabIndex = 3;
            this.lblRecTitle.Text = "Recommendation:";
            this.lblRecTitle.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblRecValue
            // 
            this.lblRecValue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(214)))), ((int)(((byte)(246)))));
            this.lblRecValue.Location = new System.Drawing.Point(20, 155);
            this.lblRecValue.Name = "lblRecValue";
            this.lblRecValue.Size = new System.Drawing.Size(240, 130);
            this.lblRecValue.TabIndex = 4;
            this.lblRecValue.Text = "Loading tips...";
            this.lblRecValue.BackColor = System.Drawing.Color.Transparent;
            this.panelInsights.ResumeLayout(false);
            this.panelInsights.PerformLayout();
            
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(47)))));
            this.ClientSize = new System.Drawing.Size(1250, 650);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartEnergyApp - Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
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

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label lblLogo;
        private UIControls.RJButton btnHouses;
        private UIControls.RJButton btnTariffs;
        private UIControls.RJButton btnManageAppliances;
        private UIControls.RJButton btnLogUsage;
        private UIControls.RJButton btnReports;
        private UIControls.RJButton btnLogout;
        
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblTitle;
        private UIControls.RJPanel panelUnits;
        private System.Windows.Forms.Label lblTotalUnitsTitle;
        private System.Windows.Forms.Label lblTotalUnits;
        private UIControls.RJPanel panelBill;
        private System.Windows.Forms.Label lblEstimatedBillTitle;
        private System.Windows.Forms.Label lblEstimatedBill;
        private UIControls.RJPanel panelAppliances;
        private System.Windows.Forms.Label lblApplianceCountTitle;
        private System.Windows.Forms.Label lblApplianceCount;
        private System.Windows.Forms.Label lblLastUpdated;
        private System.Windows.Forms.Label lblAlert;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAppliances;
        private UIControls.RJPanel panelInsights;
        private System.Windows.Forms.Label lblInsightsTitle;
        private System.Windows.Forms.Label lblForecastTitle;
        private System.Windows.Forms.Label lblForecastValue;
        private System.Windows.Forms.Label lblRecTitle;
        private System.Windows.Forms.Label lblRecValue;
    }
}
