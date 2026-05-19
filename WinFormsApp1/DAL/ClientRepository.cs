using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1.DAL
{
    /// <summary>
    /// Repository для работы с клиентами
    /// Администратор видит всех клиентов, менеджер и пользователи видят их
    /// </summary>
    public class ClientRepository
    {
        private readonly string _connectionString = AppConfig.ConnectionString;

        /// <summary>
        /// Валидирует электронную почту
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var regex = new Regex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private static bool DbColumnAllowsNull(SqlConnection conn, string tableName, string columnName)
        {
            try
            {
                using (var cmd = new SqlCommand(
                    "SELECT IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @Table AND COLUMN_NAME = @Column", conn))
                {
                    cmd.Parameters.AddWithValue("@Table", tableName);
                    cmd.Parameters.AddWithValue("@Column", columnName);
                    var obj = cmd.ExecuteScalar();
                    if (obj != null)
                    {
                        var s = obj.ToString();
                        return string.Equals(s, "YES", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        /// <summary>
        /// Валидирует телефон (простая проверка)
        /// </summary>
        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return phone.Length >= 10 && phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' ');
        }

        /// <summary>
        /// Проверяет обязательные поля
        /// </summary>
        private bool ValidateRequiredFields(string firstName, string lastName, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("❌ Имя клиента не может быть пустым", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("❌ Фамилия клиента не может быть пустой", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("❌ Некорректный формат email", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("❌ Некорректный номер телефона (минимум 10 цифр)", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Получить всех клиентов
        /// Администратор видит всех клиентов, менеджер видит всех клиентов
        /// </summary>
        public List<Client> GetAllClients()
        {
            var clients = new List<Client>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    // Be defensive: select all columns and map only those that exist
                    var cmd = new SqlCommand(
                        @"SELECT * FROM Clients ORDER BY LastName, FirstName",
                        conn
                    );

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(MapReaderToClient(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке клиентов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return clients;
        }

        /// <summary>
        /// Получить клиента по ID
        /// </summary>
        public Client? GetClientById(int clientId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        @"SELECT * FROM Clients WHERE ClientID = @ClientId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@ClientId", clientId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapReaderToClient(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при получении клиента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        /// <summary>
        /// Добавить нового клиента с валидацией
        /// </summary>
        public bool AddClient(string firstName, string lastName, string email, string phone, string city, string country, string passport)
        {
            // Валидация входных данных
            if (!ValidateRequiredFields(firstName, lastName, email, phone))
            {
                return false;
            }

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Dynamically build insert for optional columns to avoid SQL errors if DB schema differs
                    var requiredCols = new List<string> { "FirstName", "LastName", "Email", "Phone" };
                    var optional = new Dictionary<string, object?>
                    {
                        { "Passport", passport?.Trim() ?? string.Empty },
                        { "City", city ?? string.Empty },
                        { "Country", country ?? string.Empty },
                        { "BirthDate", new DateTime(1990, 1, 1) }
                    };

                    var cols = new List<string>(requiredCols);
                    var paramNames = new List<string>();
                    var cmd = new SqlCommand();
                    cmd.Connection = conn;

                    // add required params
                    cmd.Parameters.AddWithValue("@FirstName", firstName.Trim());
                    cmd.Parameters.AddWithValue("@LastName", lastName.Trim());
                    cmd.Parameters.AddWithValue("@Email", email.Trim());
                    cmd.Parameters.AddWithValue("@Phone", phone.Trim());
                    paramNames.AddRange(new[] { "@FirstName", "@LastName", "@Email", "@Phone" });

                    // check optional columns existence
                    foreach (var kv in optional)
                    {
                        if (DbColumnExists(conn, "Clients", kv.Key))
                        {
                            cols.Add(kv.Key);
                            var pName = "@" + kv.Key;
                            // if string and empty -> insert NULL to avoid UNIQUE violations on empty strings
                            if (kv.Value is string s)
                            {
                                if (string.IsNullOrWhiteSpace(s))
                                {
                                    // if DB allows NULL for this column, insert DBNull
                                    if (DbColumnAllowsNull(conn, "Clients", kv.Key))
                                    {
                                        cmd.Parameters.AddWithValue(pName, DBNull.Value);
                                    }
                                    else
                                    {
                                        // Special-case Passport: if NOT NULL and likely UNIQUE, insert short unique placeholder to avoid duplicate-key
                                        // Use a short GUID fragment to reduce risk of truncation in small varchar columns
                                        if (string.Equals(kv.Key, "Passport", StringComparison.OrdinalIgnoreCase))
                                        {
                                            var shortToken = "__empty_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                                            cmd.Parameters.AddWithValue(pName, shortToken);
                                        }
                                        else
                                        {
                                            cmd.Parameters.AddWithValue(pName, string.Empty);
                                        }
                                    }
                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue(pName, s);
                                }
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                            }
                            paramNames.Add(pName);
                        }
                    }

                    var insertCols = string.Join(", ", cols);
                    var insertParams = string.Join(", ", paramNames);
                    cmd.CommandText = $"INSERT INTO Clients ({insertCols}) VALUES ({insertParams})";

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("✅ Клиент успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    return result > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"❌ Ошибка базы данных: {sqlEx.Message}", "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при добавлении клиента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Обновить данные клиента с валидацией
        /// </summary>
        public bool UpdateClient(int clientId, string firstName, string lastName, string email, string phone, string city, string country, string passport)
        {
            // Валидация входных данных
            if (!ValidateRequiredFields(firstName, lastName, email, phone))
            {
                return false;
            }

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    var setParts = new List<string>
                    {
                        "FirstName = @FirstName",
                        "LastName = @LastName",
                        "Email = @Email",
                        "Phone = @Phone"
                    };

                    var cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.Parameters.AddWithValue("@ClientId", clientId);
                    cmd.Parameters.AddWithValue("@FirstName", firstName.Trim());
                    cmd.Parameters.AddWithValue("@LastName", lastName.Trim());
                    cmd.Parameters.AddWithValue("@Email", email.Trim());
                    cmd.Parameters.AddWithValue("@Phone", phone.Trim());

                    // optional updates
                    if (DbColumnExists(conn, "Clients", "Passport"))
                    {
                        setParts.Add("Passport = @Passport");
                        cmd.Parameters.AddWithValue("@Passport", passport?.Trim() ?? string.Empty);
                    }
                    if (DbColumnExists(conn, "Clients", "City"))
                    {
                        setParts.Add("City = @City");
                        cmd.Parameters.AddWithValue("@City", city ?? string.Empty);
                    }
                    if (DbColumnExists(conn, "Clients", "Country"))
                    {
                        setParts.Add("Country = @Country");
                        cmd.Parameters.AddWithValue("@Country", country ?? string.Empty);
                    }
                    if (DbColumnExists(conn, "Clients", "UpdatedAt"))
                    {
                        setParts.Add("UpdatedAt = GETDATE()");
                    }

                    var setClause = string.Join(", ", setParts);
                    cmd.CommandText = $"UPDATE Clients SET {setClause} WHERE ClientID = @ClientId";

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("✅ Данные клиента успешно обновлены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("⚠️ Клиент не найден или данные не изменились", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    return result > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"❌ Ошибка базы данных: {sqlEx.Message}", "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при обновлении клиента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Удалить клиента
        /// </summary>
        public bool DeleteClient(int clientId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "DELETE FROM Clients WHERE ClientID = @ClientId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@ClientId", clientId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при удалении клиента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        private Client MapReaderToClient(SqlDataReader reader)
        {
            return new Client
            {
                ClientId = SafeGetInt(reader, "ClientID", 0),
                FirstName = SafeGetString(reader, "FirstName"),
                LastName = SafeGetString(reader, "LastName"),
                Email = SafeGetString(reader, "Email"),
                Phone = SafeGetString(reader, "Phone"),
                City = SafeGetString(reader, "City"),
                Country = SafeGetString(reader, "Country"),
                Passport = SafeGetString(reader, "Passport"),
                BirthDate = SafeGetDate(reader, "BirthDate", new DateTime(1990,1,1))
            };
        }

        private static DateTime SafeGetDate(SqlDataReader r, string name, DateTime def)
        {
            try
            {
                if (!ColumnExists(r, name)) return def;
                var val = r[name];
                return val == DBNull.Value ? def : Convert.ToDateTime(val);
            }
            catch
            {
                return def;
            }
        }

        private static string SafeGetString(SqlDataReader r, string name)
        {
            try
            {
                if (!ColumnExists(r, name)) return string.Empty;
                var val = r[name];
                return val == DBNull.Value ? string.Empty : val.ToString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static int SafeGetInt(SqlDataReader r, string name, int def)
        {
            try
            {
                if (!ColumnExists(r, name)) return def;
                var val = r[name];
                return val == DBNull.Value ? def : Convert.ToInt32(val);
            }
            catch
            {
                return def;
            }
        }

        private static bool ColumnExists(SqlDataReader reader, string columnName)
        {
            try
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase)) return true;
                }
            }
            catch
            {
            }
            return false;
        }

        private static bool DbColumnExists(SqlConnection conn, string tableName, string columnName)
        {
            try
            {
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @Table AND COLUMN_NAME = @Column", conn))
                {
                    cmd.Parameters.AddWithValue("@Table", tableName);
                    cmd.Parameters.AddWithValue("@Column", columnName);
                    var obj = cmd.ExecuteScalar();
                    if (obj != null && int.TryParse(obj.ToString(), out int cnt))
                    {
                        return cnt > 0;
                    }
                }
            }
            catch
            {
            }
            return false;
        }
    }

    /// <summary>
    /// Модель клиента
    /// </summary>
    public class Client
    {
        public int ClientId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string City { get; set; } = "";
        public string Country { get; set; } = "";
        public string Passport { get; set; } = "";
        public DateTime BirthDate { get; set; } = new DateTime(1990, 1, 1);

        public override string ToString() => $"{FirstName} {LastName}";
    }
}
