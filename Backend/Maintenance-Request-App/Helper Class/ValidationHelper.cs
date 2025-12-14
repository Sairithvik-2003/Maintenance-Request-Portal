using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;

namespace Maintenance_Request_App.Helper_Class
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, pattern))
            {
                return false;
            }

            string[] parts = email.Split('@');
            string domain = parts[1];
            if (domain.Contains(".."))
            {
                return false;
            }

            return true;
        }
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(sha256.ComputeHash(bytes));
        }
    }
}
