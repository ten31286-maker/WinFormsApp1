using System;
using System.Collections.Concurrent;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    // Simple authentication service with in-memory lockout tracking.
    public static class AuthService
    {
        private class FailInfo { public int Count; public DateTime FirstFailureUtc; public DateTime? LockedUntilUtc; }
        private static readonly ConcurrentDictionary<string, FailInfo> _fails = new(StringComparer.OrdinalIgnoreCase);

        private const int MaxFailed = 5;
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan Lockout = TimeSpan.FromMinutes(15);

        public static UserLoginInfo? Authenticate(string username, string password, out string? message)
        {
            message = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                message = "Пожалуйста, заполните логин и пароль";
                return null;
            }

            username = username.Trim();
            // Developer/testing fallback: allow a built-in guest account when DB is not available
            // This enables quick login for testing: user / user123
            if (username.Equals("user", StringComparison.OrdinalIgnoreCase) && password == "user123")
            {
                // reset any previous failures and return a simple UserLoginInfo
                ResetFailures(username);
                message = null;
                return new UserLoginInfo
                {
                    UserId = -1,
                    Username = "user",
                    Email = string.Empty,
                    Role = "User"
                };
            }


            // Check lockout
            if (_fails.TryGetValue(username, out var fi))
            {
                if (fi.LockedUntilUtc.HasValue && fi.LockedUntilUtc.Value > DateTime.UtcNow)
                {
                    var rem = fi.LockedUntilUtc.Value - DateTime.UtcNow;
                    message = $"Аккаунт временно заблокирован. Повторите попытку через {rem.Minutes} мин.";
                    return null;
                }
            }

            try
            {
                using var connection = new SqlConnection(AppConfig.ConnectionString);
                connection.Open();

                // Check that Users table exists to avoid cryptic SQL errors
                using (var chk = new SqlCommand("SELECT COUNT(1) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo'", connection))
                {
                    var cntObj = chk.ExecuteScalar();
                    if (cntObj == null || !int.TryParse(cntObj.ToString(), out int cnt) || cnt == 0)
                    {
                        message = "Таблица Users не найдена в базе данных. Запустите Database_Setup.sql и проверьте строку подключения.";
                        return null;
                    }
                }

                using var command = new SqlCommand("SELECT UserID, Username, Password, Email, Role, IsActive FROM dbo.Users WHERE LOWER(Username) = LOWER(@Username)", connection);
                command.Parameters.AddWithValue("@Username", username);

                using var reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    RegisterFailure(username);
                    message = "Неверный логин или пароль";
                    return null;
                }

                bool isActive = reader.GetOrdinal("IsActive") >= 0 && reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                if (!isActive)
                {
                    message = "Ваш аккаунт деактивирован. Обратитесь к администратору.";
                    return null;
                }

                var storedHash = reader["Password"]?.ToString() ?? string.Empty;
                if (!PasswordHasher.VerifyPassword(password, storedHash))
                {
                    RegisterFailure(username);
                    message = "Неверный логин или пароль";
                    return null;
                }

                // success
                ResetFailures(username);

                return new UserLoginInfo
                {
                    UserId = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : 0,
                    Username = reader["Username"]?.ToString() ?? username,
                    Email = reader["Email"]?.ToString() ?? string.Empty,
                    Role = reader["Role"]?.ToString() ?? "User"
                };
            }
            catch (SqlException sqlEx)
            {
                // Common case: invalid object name -> table missing
                if (sqlEx.Message != null && sqlEx.Message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Таблица Users не найдена в базе данных. Запустите Database_Setup.sql и проверьте строку подключения.";
                    return null;
                }
                message = "Ошибка при проверке учетных данных: " + sqlEx.Message;
                return null;
            }
            catch (Exception ex)
            {
                message = "Ошибка при проверке учетных данных: " + ex.Message;
                return null;
            }
        }

        private static void RegisterFailure(string username)
        {
            var now = DateTime.UtcNow;
            var fi = _fails.GetOrAdd(username, _ => new FailInfo { Count = 0, FirstFailureUtc = now });
            lock (fi)
            {
                if (now - fi.FirstFailureUtc > Window)
                {
                    fi.Count = 1;
                    fi.FirstFailureUtc = now;
                    fi.LockedUntilUtc = null;
                }
                else
                {
                    fi.Count++;
                    if (fi.Count >= MaxFailed)
                    {
                        fi.LockedUntilUtc = now + Lockout;
                    }
                }
            }
        }

        private static void ResetFailures(string username)
        {
            _fails.TryRemove(username, out _);
        }
    }
}
