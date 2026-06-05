using System.Collections.Generic;

namespace SmartEnergyApp.Models
{
    public class User
    {
        public int idUser { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PhoneNumber { get; set; }
        
        public List<House> Houses { get; set; } = new List<House>();
    }
}
