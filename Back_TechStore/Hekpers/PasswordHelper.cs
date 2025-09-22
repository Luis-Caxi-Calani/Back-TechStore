using Back_TechStore.Models;
using Microsoft.AspNetCore.Identity;

namespace Back_TechStore.Hekpers
{

    public static class PasswordHelper
    {
        private static readonly PasswordHasher<Cliente> _hasher = new();

        public static string HashPassword(Cliente cliente, string password)
        {
            return _hasher.HashPassword(cliente, password);
        }

        public static bool VerifyPassword(Cliente cliente, string hashedPassword, string providedPassword)
        {
            var result = _hasher.VerifyHashedPassword(cliente, hashedPassword, providedPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
