using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Net.Mail;

namespace WinFormsApp1
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // bytes
        private const int KeySize = 32; // bytes
        private const int Iterations = 100_000;

        // Format: {iterations}.{saltBase64}.{hashBase64}
        public static string HashPassword(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));

            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            var key = derive.GetBytes(KeySize);

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (password == null) return false;
            if (string.IsNullOrWhiteSpace(storedHash)) return false;

            try
            {
                // New format: iterations.salt.key (PBKDF2)
                if (storedHash.Contains('.'))
                {
                    var parts = storedHash.Split('.', 3);
                    if (parts.Length != 3) return false;

                    int iterations = int.Parse(parts[0]);
                    var salt = Convert.FromBase64String(parts[1]);
                    var key = Convert.FromBase64String(parts[2]);

                    using var derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
                    var keyToCheck = derive.GetBytes(key.Length);

                    return CryptographicOperations.FixedTimeEquals(keyToCheck, key);
                }

                // Fallback: legacy SHA256 base64 (no salt). Compare SHA256(password) base64 to storedHash
                using (var sha256 = SHA256.Create())
                {
                    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                    var computedBase64 = Convert.ToBase64String(hashedBytes);
                    var a = Encoding.UTF8.GetBytes(computedBase64);
                    var b = Encoding.UTF8.GetBytes(storedHash);
                    return CryptographicOperations.FixedTimeEquals(a, b);
                }
            }
            catch
            {
                return false;
            }
        }

        public static (bool IsValid, string Message) ValidatePasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password)) return (false, "❌ Пароль пустой");
            if (password.Length < 8) return (false, "❌ Пароль должен содержать минимум 8 символов");
            if (!Regex.IsMatch(password, "[A-Z]")) return (false, "❌ Пароль должен содержать минимум одну прописную букву (A-Z)");
            if (!Regex.IsMatch(password, "[0-9]")) return (false, "❌ Пароль должен содержать минимум одну цифру (0-9)");
            return (true, "✅ Пароль безопасный");
        }
    }

    public static class EmailValidator
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }
    }
}
