using System;
using System.Security.Cryptography;
using System.Text;

namespace PrototypeFinalProject
{
    internal static class SecurityHelper
    {
        /// <summary>
        /// Hashes a password using SHA256 and returns the hexadecimal string representation.
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder result = new StringBuilder();
                foreach (byte b in bytes)
                {
                    result.Append(b.ToString("x2"));
                }
                return result.ToString();
            }
        }
    }
}