using MySql.Data.MySqlClient;

namespace SmartEnergyApp.DataAccess
{
    public static class DBHelper
    {
        // Connection string matching the requested parameters
        private static readonly string ConnectionString = "Server=localhost;Database=smart_energy_db;Uid=root;Pwd=root;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
