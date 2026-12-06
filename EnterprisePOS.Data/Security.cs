using System;
using System.Security.Cryptography;
using System.Text;

namespace EnterprisePOS.Data
{
    public static class PasswordHasher
    {
        public static bool VerifySha256(string salt, string password, string expectedHexHash)
        {
            if (string.IsNullOrEmpty(salt) || password == null || string.IsNullOrEmpty(expectedHexHash))
                return false;

            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(salt + password);
                byte[] hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder(64);
                foreach (byte b in hash)
                    sb.Append(b.ToString("X2"));

                return string.Equals(sb.ToString(), expectedHexHash, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
