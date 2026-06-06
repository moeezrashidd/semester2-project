using System;
using SmartEnergyApp.DataAccess;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService()
        {
            _userRepository = new UserRepository();
        }

        public bool Login(string username, string password)
        {
            try
            {
                User user = _userRepository.GetUserByUsername(username);
                if (user != null && user.PasswordHash == password)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Login: {ex.Message}");
            }
            return false;
        }

        public bool Register(string username, string email, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return false;
                }

                User existingUser = _userRepository.GetUserByUsername(username);
                if (existingUser != null)
                {
                    return false; // User already exists
                }

                return _userRepository.InsertUser(username, email, password);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Register: {ex.Message}");
                return false;
            }
        }

        public User GetUserById(int userId)
        {
            try
            {
                return _userRepository.GetUserById(userId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetUserById: {ex.Message}");
                return null;
            }
        }
    }
}
