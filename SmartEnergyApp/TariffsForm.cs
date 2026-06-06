using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SmartEnergyApp.DataAccess;

namespace SmartEnergyApp
{
    public partial class TariffsForm : Form
    {
        public TariffsForm()
        {
            InitializeComponent();
        }

        private void TariffsForm_Load(object sender, EventArgs e)
        {
            LoadTariffs();
        }

        private void LoadTariffs()
        {
            try
            {
                using (MySqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT tt.Name AS 'Tariff Type', ts.UnitFrom AS 'From Unit', ts.UnitTo AS 'To Unit', ts.RatePerUnit AS 'Rate Per Unit (Rs)'
                        FROM TariffSlabs ts
                        JOIN TariffTypes tt ON ts.TariffTypes_idTariffTypes = tt.idTariffTypes
                        ORDER BY tt.Name, ts.UnitFrom";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvTariffs.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tariffs: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
