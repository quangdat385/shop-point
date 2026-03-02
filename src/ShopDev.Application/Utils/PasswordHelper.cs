using BCrypt.Net;
namespace ShopDev.Application.Utils
{
    public static class PasswordHelper
    {
        private const int WorkFactor = 10;
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
