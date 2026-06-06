namespace SmartEnergyApp
{
    partial class ApplianceForm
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
            this.panelNavbar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmbHouseFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterHouse = new System.Windows.Forms.Label();
            this.dgvAppliances = new System.Windows.Forms.DataGridView();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.TextBox();
            this.lblWattage = new System.Windows.Forms.Label();
            this.numWattage = new System.Windows.Forms.NumericUpDown();
            this.lblHouse = new System.Windows.Forms.Label();
            this.cmbHouse = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblAvgHours = new System.Windows.Forms.Label();
            this.numAvgHours = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.chkSchedulerEnabled = new System.Windows.Forms.CheckBox();
            this.lblSchedulerInterval = new System.Windows.Forms.Label();
            this.numSchedulerInterval = new System.Windows.Forms.NumericUpDown();
            this.panelNavbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppliances)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWattage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAvgHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSchedulerInterval)).BeginInit();
            this.SuspendLayout();
            // 
            // panelNavbar
            // 
            this.panelNavbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.panelNavbar.Controls.Add(this.lblFilterHouse);
            this.panelNavbar.Controls.Add(this.cmbHouseFilter);
            this.panelNavbar.Controls.Add(this.lblTitle);
            this.panelNavbar.Controls.Add(this.btnClose);
            this.panelNavbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNavbar.Location = new System.Drawing.Point(0, 0);
            this.panelNavbar.Name = "panelNavbar";
            this.panelNavbar.Size = new System.Drawing.Size(600, 50);
            this.panelNavbar.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(109, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Appliances";
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(513, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 27);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmbHouseFilter
            // 
            this.cmbHouseFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHouseFilter.FormattingEnabled = true;
            this.cmbHouseFilter.Location = new System.Drawing.Point(340, 15);
            this.cmbHouseFilter.Name = "cmbHouseFilter";
            this.cmbHouseFilter.Size = new System.Drawing.Size(150, 21);
            this.cmbHouseFilter.TabIndex = 2;
            this.cmbHouseFilter.SelectedIndexChanged += new System.EventHandler(this.cmbHouseFilter_SelectedIndexChanged);
            // 
            // lblFilterHouse
            // 
            this.lblFilterHouse.AutoSize = true;
            this.lblFilterHouse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilterHouse.ForeColor = System.Drawing.Color.White;
            this.lblFilterHouse.Location = new System.Drawing.Point(265, 17);
            this.lblFilterHouse.Name = "lblFilterHouse";
            this.lblFilterHouse.Size = new System.Drawing.Size(71, 15);
            this.lblFilterHouse.TabIndex = 3;
            this.lblFilterHouse.Text = "Filter House:";
            // 
            // dgvAppliances
            // 
            this.dgvAppliances.AllowUserToAddRows = false;
            this.dgvAppliances.AllowUserToDeleteRows = false;
            this.dgvAppliances.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppliances.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppliances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppliances.Location = new System.Drawing.Point(17, 65);
            this.dgvAppliances.MultiSelect = false;
            this.dgvAppliances.Name = "dgvAppliances";
            this.dgvAppliances.ReadOnly = true;
            this.dgvAppliances.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppliances.Size = new System.Drawing.Size(571, 200);
            this.dgvAppliances.TabIndex = 1;
            this.dgvAppliances.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppliances_CellClick);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblName.Location = new System.Drawing.Point(17, 280);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(46, 17);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(80, 280);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 20);
            this.txtName.TabIndex = 3;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblType.Location = new System.Drawing.Point(280, 280);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(39, 17);
            this.lblType.TabIndex = 4;
            this.lblType.Text = "Type:";
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(330, 280);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(100, 20);
            this.txtType.TabIndex = 5;
            // 
            // lblWattage
            // 
            this.lblWattage.AutoSize = true;
            this.lblWattage.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblWattage.Location = new System.Drawing.Point(450, 280);
            this.lblWattage.Name = "lblWattage";
            this.lblWattage.Size = new System.Drawing.Size(60, 17);
            this.lblWattage.TabIndex = 6;
            this.lblWattage.Text = "Wattage:";
            // 
            // numWattage
            // 
            this.numWattage.Location = new System.Drawing.Point(510, 280);
            this.numWattage.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numWattage.Name = "numWattage";
            this.numWattage.Size = new System.Drawing.Size(78, 20);
            this.numWattage.TabIndex = 7;
            // 
            // lblHouse
            // 
            this.lblHouse.AutoSize = true;
            this.lblHouse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHouse.Location = new System.Drawing.Point(17, 320);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(48, 17);
            this.lblHouse.TabIndex = 8;
            this.lblHouse.Text = "House:";
            // 
            // cmbHouse
            // 
            this.cmbHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHouse.FormattingEnabled = true;
            this.cmbHouse.Location = new System.Drawing.Point(80, 320);
            this.cmbHouse.Name = "cmbHouse";
            this.cmbHouse.Size = new System.Drawing.Size(180, 21);
            this.cmbHouse.TabIndex = 9;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCategory.Location = new System.Drawing.Point(280, 320);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(64, 17);
            this.lblCategory.TabIndex = 10;
            this.lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(350, 320);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(100, 21);
            this.cmbCategory.TabIndex = 11;
            // 
            // lblAvgHours
            // 
            this.lblAvgHours.AutoSize = true;
            this.lblAvgHours.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAvgHours.Location = new System.Drawing.Point(460, 320);
            this.lblAvgHours.Name = "lblAvgHours";
            this.lblAvgHours.Size = new System.Drawing.Size(73, 17);
            this.lblAvgHours.TabIndex = 12;
            this.lblAvgHours.Text = "Avg. Hours:";
            // 
            // numAvgHours
            // 
            this.numAvgHours.DecimalPlaces = 1;
            this.numAvgHours.Location = new System.Drawing.Point(535, 320);
            this.numAvgHours.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.numAvgHours.Name = "numAvgHours";
            this.numAvgHours.Size = new System.Drawing.Size(53, 20);
            this.numAvgHours.TabIndex = 13;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(80, 370);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(180, 370);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 30);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(280, 370);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // chkSchedulerEnabled
            // 
            this.chkSchedulerEnabled.AutoSize = true;
            this.chkSchedulerEnabled.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkSchedulerEnabled.Location = new System.Drawing.Point(80, 350);
            this.chkSchedulerEnabled.Name = "chkSchedulerEnabled";
            this.chkSchedulerEnabled.Size = new System.Drawing.Size(136, 21);
            this.chkSchedulerEnabled.TabIndex = 17;
            this.chkSchedulerEnabled.Text = "Use Scheduler Log";
            this.chkSchedulerEnabled.UseVisualStyleBackColor = true;
            // 
            // lblSchedulerInterval
            // 
            this.lblSchedulerInterval.AutoSize = true;
            this.lblSchedulerInterval.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSchedulerInterval.Location = new System.Drawing.Point(240, 350);
            this.lblSchedulerInterval.Name = "lblSchedulerInterval";
            this.lblSchedulerInterval.Size = new System.Drawing.Size(87, 17);
            this.lblSchedulerInterval.TabIndex = 18;
            this.lblSchedulerInterval.Text = "Interval (min):";
            // 
            // numSchedulerInterval
            // 
            this.numSchedulerInterval.Location = new System.Drawing.Point(330, 350);
            this.numSchedulerInterval.Maximum = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numSchedulerInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSchedulerInterval.Name = "numSchedulerInterval";
            this.numSchedulerInterval.Size = new System.Drawing.Size(60, 20);
            this.numSchedulerInterval.TabIndex = 19;
            this.numSchedulerInterval.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // ApplianceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(600, 420);
            this.Controls.Add(this.chkSchedulerEnabled);
            this.Controls.Add(this.lblSchedulerInterval);
            this.Controls.Add(this.numSchedulerInterval);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.numAvgHours);
            this.Controls.Add(this.lblAvgHours);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbHouse);
            this.Controls.Add(this.lblHouse);
            this.Controls.Add(this.numWattage);
            this.Controls.Add(this.lblWattage);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.dgvAppliances);
            this.Controls.Add(this.panelNavbar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ApplianceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Appliances";
            this.Load += new System.EventHandler(this.ApplianceForm_Load);
            this.panelNavbar.ResumeLayout(false);
            this.panelNavbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppliances)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWattage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAvgHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSchedulerInterval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panelNavbar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ComboBox cmbHouseFilter;
        private System.Windows.Forms.Label lblFilterHouse;
        private System.Windows.Forms.DataGridView dgvAppliances;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lblWattage;
        private System.Windows.Forms.NumericUpDown numWattage;
        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.ComboBox cmbHouse;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblAvgHours;
        private System.Windows.Forms.NumericUpDown numAvgHours;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.CheckBox chkSchedulerEnabled;
        private System.Windows.Forms.Label lblSchedulerInterval;
        private System.Windows.Forms.NumericUpDown numSchedulerInterval;
    }
}
