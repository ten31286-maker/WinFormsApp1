using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace WinFormsApp1.DAL
{
    /// <summary>
    /// Repository для работы с пользователями
    /// </summary>
    public class UserRepository
    {
        private readonly string _connectionString = AppConfig.ConnectionString;
        private const string DefaultRole = "User";

        /// <summary>
        /// Получить пользователя по логину и паролю
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when username or password is empty</exception>
        /// <exception cref="SqlException">Thrown when database operation fails</exception>
        public User? GetUserByCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty", nameof(username));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty", nameof(password));

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT UserID, Username, Email, FirstName, LastName, Phone, Role, IsActive FROM Users WHERE Username = @Username AND Password = @Password AND IsActive = 1",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = (int)reader["UserID"],
                                Username = reader["Username"].ToString() ?? "",
                                Email = reader["Email"].ToString() ?? "",
                                FirstName = reader["FirstName"].ToString() ?? "",
                                LastName = reader["LastName"].ToString() ?? "",
                                Phone = reader["Phone"].ToString() ?? "",
                                Role = reader["Role"].ToString() ?? DefaultRole,
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Database connection error occurred", ex);
            }

            return null;
        }

        /// <summary>
        /// Получить пользователя по ID
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when userId is less than 1</exception>
        /// <exception cref="SqlException">Thrown when database operation fails</exception>
        public User? GetUserById(int userId)
        {
            if (userId < 1)
                throw new ArgumentException("UserId must be greater than 0", nameof(userId));

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT UserID, Username, Email, FirstName, LastName, Phone, Role, IsActive FROM Users WHERE UserID = @UserId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = (int)reader["UserID"],
                                Username = reader["Username"].ToString() ?? "",
                                Email = reader["Email"].ToString() ?? "",
                                FirstName = reader["FirstName"].ToString() ?? "",
                                LastName = reader["LastName"].ToString() ?? "",
                                Phone = reader["Phone"].ToString() ?? "",
                                Role = reader["Role"].ToString() ?? DefaultRole,
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Database operation failed", ex);
            }

            return null;
        }

        /// <summary>
        /// Получить всех активных пользователей
        /// </summary>
        /// <exception cref="SqlException">Thrown when database operation fails</exception>
        public List<User> GetAllActiveUsers()
        {
            var users = new List<User>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT UserID, Username, Email, FirstName, LastName, Phone, Role, IsActive FROM Users WHERE IsActive = 1 ORDER BY FirstName, LastName",
                        conn
                    );

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = (int)reader["UserID"],
                                Username = reader["Username"].ToString() ?? "",
                                Email = reader["Email"].ToString() ?? "",
                                FirstName = reader["FirstName"].ToString() ?? "",
                                LastName = reader["LastName"].ToString() ?? "",
                                Phone = reader["Phone"].ToString() ?? "",
                                Role = reader["Role"].ToString() ?? DefaultRole,
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Failed to load users from database", ex);
            }

            return users;
        }

        /// <summary>
        /// Обновить время последнего входа
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when userId is less than 1</exception>
        /// <exception cref="SqlException">Thrown when database operation fails</exception>
        public void UpdateLastLogin(int userId)
        {
            if (userId < 1)
                throw new ArgumentException("UserId must be greater than 0", nameof(userId));

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserID = @UserId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Failed to update user last login date", ex);
            }
        }

        /// <summary>
        /// Проверить, существует ли пользователь с таким логином
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when username is empty</exception>
        /// <exception cref="SqlException">Thrown when database operation fails</exception>
        public bool UsernameExists(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty", nameof(username));

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Username = @Username",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@Username", username);

                    conn.Open();
                    var count = (int?)cmd.ExecuteScalar() ?? 0;
                    return count > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Failed to check if username exists", ex);
            }
        }
    }

    /// <summary>
    /// Модель пользователя
    /// </summary>
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginDate { get; set; }
    }
}
 