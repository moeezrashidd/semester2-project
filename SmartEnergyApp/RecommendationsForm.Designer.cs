namespace SmartEnergyApp
{
    partial class RecommendationsForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSelectHouse = new System.Windows.Forms.Label();
            this.cmbHouses = new System.Windows.Forms.ComboBox();
            this.dgvRecommendations = new System.Windows.Forms.DataGridView();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnImplement = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendations)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(306, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Energy Saving Suggestions";
            // 
            // lblSelectHouse
            // 
            this.lblSelectHouse.AutoSize = true;
            this.lblSelectHouse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSelectHouse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectHouse.Location = new System.Drawing.Point(450, 28);
            this.lblSelectHouse.Name = "lblSelectHouse";
            this.lblSelectHouse.Size = new System.Drawing.Size(91, 19);
            this.lblSelectHouse.TabIndex = 1;
            this.lblSelectHouse.Text = "Select House:";
            // 
            // cmbHouses
            // 
            this.cmbHouses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHouses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHouses.FormattingEnabled = true;
            this.cmbHouses.Location = new System.Drawing.Point(550, 25);
            this.cmbHouses.Name = "cmbHouses";
            this.cmbHouses.Size = new System.Drawing.Size(220, 25);
            this.cmbHouses.TabIndex = 2;
            this.cmbHouses.SelectedIndexChanged += new System.EventHandler(this.cmbHouses_SelectedIndexChanged);
            // 
            // dgvRecommendations
            // 
            this.dgvRecommendations.AllowUserToAddRows = false;
            this.dgvRecommendations.AllowUserToDeleteRows = false;
            this.dgvRecommendations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecommendations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecommendations.Location = new System.Drawing.Point(25, 75);
            this.dgvRecommendations.MultiSelect = false;
            this.dgvRecommendations.Name = "dgvRecommendations";
            this.dgvRecommendations.ReadOnly = true;
            this.dgvRecommendations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecommendations.Size = new System.Drawing.Size(745, 300);
            this.dgvRecommendations.TabIndex = 3;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(25, 395);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(200, 35);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Generate Recommendations";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnImplement
            // 
            this.btnImplement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnImplement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImplement.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImplement.ForeColor = System.Drawing.Color.White;
            this.btnImplement.Location = new System.Drawing.Point(240, 395);
            this.btnImplement.Name = "btnImplement";
            this.btnImplement.Size = new System.Drawing.Size(150, 35);
            this.btnImplement.TabIndex = 5;
            this.btnImplement.Text = "Mark Implemented";
            this.btnImplement.UseVisualStyleBackColor = false;
            this.btnImplement.Click += new System.EventHandler(this.btnImplement_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Maroon;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(405, 395);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(670, 395);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // RecommendationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnImplement);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.dgvRecommendations);
            this.Controls.Add(this.cmbHouses);
            this.Controls.Add(this.lblSelectHouse);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RecommendationsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Recommendations Suggestions";
            this.Load += new System.EventHandler(this.RecommendationsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSelectHouse;
        private System.Windows.Forms.ComboBox cmbHouses;
        private System.Windows.Forms.DataGridView dgvRecommendations;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnImplement;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
    }
}
