using System;
using System.Windows.Forms;
using SmartEnergyApp.DataAccess;

namespace SmartEnergyApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                // Initialize database on startup
                DBHelper.EnsureDatabaseCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
