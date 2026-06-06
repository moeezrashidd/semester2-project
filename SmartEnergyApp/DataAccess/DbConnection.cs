using System.Configuration;
using MySql.Data.MySqlClient;

namespace SmartEnergyApp.DataAccess
{
    public class DbConnection
    {
        private readonly string _connectionString;

        public DbConnection()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["MySqlConn"]?.ConnectionString 
                ?? "Server=localhost;Port=3306;Database=smartenergy;Uid=root;Pwd=root;SslMode=None;AllowPublicKeyRetrieval=True;";
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
