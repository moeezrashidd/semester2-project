namespace SmartEnergyApp
{
    partial class HouseManagementForm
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
            this.dgvHouses = new System.Windows.Forms.DataGridView();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.grpScheduler = new System.Windows.Forms.GroupBox();
            this.rdoMonthly = new System.Windows.Forms.RadioButton();
            this.rdoDaily = new System.Windows.Forms.RadioButton();
            this.numMeterReading = new System.Windows.Forms.NumericUpDown();
            this.lblMeterReading = new System.Windows.Forms.Label();
            this.txtMeterSerial = new System.Windows.Forms.TextBox();
            this.lblMeterSerial = new System.Windows.Forms.Label();
            this.cmbTariffType = new System.Windows.Forms.ComboBox();
            this.lblTariffType = new System.Windows.Forms.Label();
            this.numBudget = new System.Windows.Forms.NumericUpDown();
            this.lblBudget = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtHouseName = new System.Windows.Forms.TextBox();
            this.lblHouseName = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouses)).BeginInit();
            this.grpEditor.SuspendLayout();
            this.grpScheduler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMeterReading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBudget)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHouses
            // 
            this.dgvHouses.AllowUserToAddRows = false;
            this.dgvHouses.AllowUserToDeleteRows = false;
            this.dgvHouses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHouses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHouses.Location = new System.Drawing.Point(25, 75);
            this.dgvHouses.MultiSelect = false;
            this.dgvHouses.Name = "dgvHouses";
            this.dgvHouses.ReadOnly = true;
            this.dgvHouses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHouses.Size = new System.Drawing.Size(430, 350);
            this.dgvHouses.TabIndex = 0;
            this.dgvHouses.SelectionChanged += new System.EventHandler(this.dgvHouses_SelectionChanged);
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFormTitle.Location = new System.Drawing.Point(20, 20);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(288, 30);
            this.lblFormTitle.TabIndex = 1;
            this.lblFormTitle.Text = "House & Meter Management";
            // 
            // grpEditor
            // 
            this.grpEditor.Controls.Add(this.grpScheduler);
            this.grpEditor.Controls.Add(this.numMeterReading);
            this.grpEditor.Controls.Add(this.lblMeterReading);
            this.grpEditor.Controls.Add(this.txtMeterSerial);
            this.grpEditor.Controls.Add(this.lblMeterSerial);
            this.grpEditor.Controls.Add(this.cmbTariffType);
            this.grpEditor.Controls.Add(this.lblTariffType);
            this.grpEditor.Controls.Add(this.numBudget);
            this.grpEditor.Controls.Add(this.lblBudget);
            this.grpEditor.Controls.Add(this.txtAddress);
            this.grpEditor.Controls.Add(this.lblAddress);
            this.grpEditor.Controls.Add(this.txtHouseName);
            this.grpEditor.Controls.Add(this.lblHouseName);
            this.grpEditor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpEditor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.grpEditor.Location = new System.Drawing.Point(475, 65);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(350, 360);
            this.grpEditor.TabIndex = 2;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "House Details";
            // 
            // grpScheduler
            // 
            this.grpScheduler.Controls.Add(this.rdoMonthly);
            this.grpScheduler.Controls.Add(this.rdoDaily);
            this.grpScheduler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.grpScheduler.Location = new System.Drawing.Point(20, 290);
            this.grpScheduler.Name = "grpScheduler";
            this.grpScheduler.Size = new System.Drawing.Size(310, 55);
            this.grpScheduler.TabIndex = 12;
            this.grpScheduler.TabStop = false;
            this.grpScheduler.Text = "Usage Scheduler Mode";
            // 
            // rdoMonthly
            // 
            this.rdoMonthly.AutoSize = true;
            this.rdoMonthly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoMonthly.Location = new System.Drawing.Point(160, 23);
            this.rdoMonthly.Name = "rdoMonthly";
            this.rdoMonthly.Size = new System.Drawing.Size(126, 19);
            this.rdoMonthly.TabIndex = 1;
            this.rdoMonthly.Text = "Auto Monthly Add";
            this.rdoMonthly.UseVisualStyleBackColor = true;
            // 
            // rdoDaily
            // 
            this.rdoDaily.AutoSize = true;
            this.rdoDaily.Checked = true;
            this.rdoDaily.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoDaily.Location = new System.Drawing.Point(20, 23);
            this.rdoDaily.Name = "rdoDaily";
            this.rdoDaily.Size = new System.Drawing.Size(107, 19);
            this.rdoDaily.TabIndex = 0;
            this.rdoDaily.TabStop = true;
            this.rdoDaily.Text = "Auto Daily Add";
            this.rdoDaily.UseVisualStyleBackColor = true;
            // 
            // numMeterReading
            // 
            this.numMeterReading.DecimalPlaces = 2;
            this.numMeterReading.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numMeterReading.Location = new System.Drawing.Point(180, 250);
            this.numMeterReading.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numMeterReading.Name = "numMeterReading";
            this.numMeterReading.Size = new System.Drawing.Size(150, 25);
            this.numMeterReading.TabIndex = 11;
            // 
            // lblMeterReading
            // 
            this.lblMeterReading.AutoSize = true;
            this.lblMeterReading.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeterReading.Location = new System.Drawing.Point(180, 230);
            this.lblMeterReading.Name = "lblMeterReading";
            this.lblMeterReading.Size = new System.Drawing.Size(106, 15);
            this.lblMeterReading.TabIndex = 10;
            this.lblMeterReading.Text = "Current Reading:";
            // 
            // txtMeterSerial
            // 
            this.txtMeterSerial.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMeterSerial.Location = new System.Drawing.Point(20, 250);
            this.txtMeterSerial.Name = "txtMeterSerial";
            this.txtMeterSerial.Size = new System.Drawing.Size(140, 25);
            this.txtMeterSerial.TabIndex = 9;
            // 
            // lblMeterSerial
            // 
            this.lblMeterSerial.AutoSize = true;
            this.lblMeterSerial.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeterSerial.Location = new System.Drawing.Point(20, 230);
            this.lblMeterSerial.Name = "lblMeterSerial";
            this.lblMeterSerial.Size = new System.Drawing.Size(89, 15);
            this.lblMeterSerial.TabIndex = 8;
            this.lblMeterSerial.Text = "Meter Serial No:";
            // 
            // cmbTariffType
            // 
            this.cmbTariffType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTariffType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTariffType.FormattingEnabled = true;
            this.cmbTariffType.Location = new System.Drawing.Point(180, 185);
            this.cmbTariffType.Name = "cmbTariffType";
            this.cmbTariffType.Size = new System.Drawing.Size(150, 25);
            this.cmbTariffType.TabIndex = 7;
            // 
            // lblTariffType
            // 
            this.lblTariffType.AutoSize = true;
            this.lblTariffType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTariffType.Location = new System.Drawing.Point(180, 165);
            this.lblTariffType.Name = "lblTariffType";
            this.lblTariffType.Size = new System.Drawing.Size(65, 15);
            this.lblTariffType.TabIndex = 6;
            this.lblTariffType.Text = "Tariff Type:";
            // 
            // numBudget
            // 
            this.numBudget.DecimalPlaces = 2;
            this.numBudget.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numBudget.Location = new System.Drawing.Point(20, 185);
            this.numBudget.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numBudget.Name = "numBudget";
            this.numBudget.Size = new System.Drawing.Size(140, 25);
            this.numBudget.TabIndex = 5;
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBudget.Location = new System.Drawing.Point(20, 165);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(95, 15);
            this.lblBudget.TabIndex = 4;
            this.lblBudget.Text = "Monthly Budget:";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.Location = new System.Drawing.Point(20, 120);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(310, 25);
            this.txtAddress.TabIndex = 3;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.Location = new System.Drawing.Point(20, 100);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(52, 15);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Address:";
            // 
            // txtHouseName
            // 
            this.txtHouseName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHouseName.Location = new System.Drawing.Point(20, 55);
            this.txtHouseName.Name = "txtHouseName";
            this.txtHouseName.Size = new System.Drawing.Size(310, 25);
            this.txtHouseName.TabIndex = 1;
            // 
            // lblHouseName
            // 
            this.lblHouseName.AutoSize = true;
            this.lblHouseName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHouseName.Location = new System.Drawing.Point(20, 35);
            this.lblHouseName.Name = "lblHouseName";
            this.lblHouseName.Size = new System.Drawing.Size(78, 15);
            this.lblHouseName.TabIndex = 0;
            this.lblHouseName.Text = "House Name:";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(25, 445);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add House";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(140, 445);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 35);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Maroon;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(255, 445);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(370, 445);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 35);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Clear";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(740, 445);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(85, 35);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // HouseManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 500);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpEditor);
            this.Controls.Add(this.lblFormTitle);
            this.Controls.Add(this.dgvHouses);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "HouseManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "House & Meter Management";
            this.Load += new System.EventHandler(this.HouseManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouses)).EndInit();
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.grpScheduler.ResumeLayout(false);
            this.grpScheduler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMeterReading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBudget)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvHouses;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.Label lblHouseName;
        private System.Windows.Forms.TextBox txtHouseName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.NumericUpDown numBudget;
        private System.Windows.Forms.Label lblTariffType;
        private System.Windows.Forms.ComboBox cmbTariffType;
        private System.Windows.Forms.Label lblMeterSerial;
        private System.Windows.Forms.TextBox txtMeterSerial;
        private System.Windows.Forms.Label lblMeterReading;
        private System.Windows.Forms.NumericUpDown numMeterReading;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpScheduler;
        private System.Windows.Forms.RadioButton rdoMonthly;
        private System.Windows.Forms.RadioButton rdoDaily;
    }
}
