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
                ?? "Server=mysql-ece662f-smartenergyapp-092a.j.aivencloud.com;Port=21243;Database=defaultdb;Uid=avnadmin;Pwd=AVNS_f2OLWDH0hIaxQuP6EeV;SslMode=Required;AllowPublicKeyRetrieval=True;";
        }
    

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
