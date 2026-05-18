using System.Collections.Generic;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.DataAccess
{
    public class UserRepository
    {
        private readonly DbConnection _db;

        public UserRepository()
        {
            _db = new DbConnection();
        }

        public User GetUserByUsername(string username)
        {
            return null; // TODO: Implement DB retrieval
        }
    }
}
