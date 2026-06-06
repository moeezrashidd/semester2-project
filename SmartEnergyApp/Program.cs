using System;
using SmartEnergyApp.DataAccess;
using System.Windows.Forms;
namespace SmartEnergyApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Ensure all required tables exist before UI starts
            DBHelper.EnsureDatabaseCreated();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
