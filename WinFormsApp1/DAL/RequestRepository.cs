using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinFormsApp1.DAL
{
    /// <summary>
    /// Repository для работы с заявками на туры
    /// </summary>
    public class RequestRepository
    {
        private readonly string _connectionString = AppConfig.ConnectionString;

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

        /// <summary>
        /// Получить все заявки
        /// Администратор видит все заявки, менеджер видит все заявки
        /// </summary>
        public List<Request> GetAllRequests()
        {
            var requests = new List<Request>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        @"SELECT * FROM Requests ORDER BY RequestDate DESC",
                        conn
                    );

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(MapReaderToRequest(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке заявок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return requests;
        }

        /// <summary>
        /// Получить заявки по клиенту
        /// </summary>
        public List<Request> GetRequestsByClient(int clientId)
        {
            var requests = new List<Request>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        @"SELECT * FROM Requests WHERE ClientID = @ClientId ORDER BY RequestDate DESC",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@ClientId", clientId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(MapReaderToRequest(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке заявок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return requests;
        }

        /// <summary>
        /// Добавить новую заявку
        /// </summary>
        public bool AddRequest(Request request)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    // Ensure RequestDate is set to now if not provided
                    if (request.RequestDate == DateTime.MinValue)
                        request.RequestDate = DateTime.Now;

                    // Determine which column name for total exists in DB
                    conn.Open();
                    string totalCol = null;
                    foreach (var candidate in new[] { "TotalPrice", "TotalAmount", "Общая_стоимость" })
                    {
                        if (DbColumnExists(conn, "Requests", candidate))
                        {
                            totalCol = candidate;
                            break;
                        }
                    }

                    if (totalCol == null)
                    {
                        // fallback to TotalPrice if schema unexpected
                        totalCol = "TotalPrice";
                    }

                    var cmdText = $@"INSERT INTO Requests (ClientID, TourID, EmployeeID, RequestDate, Status, Notes, [{totalCol}])
                          VALUES (@ClientId, @TourId, @EmployeeId, @RequestDate, @Status, @Notes, @TotalAmount)";

                    var cmd = new SqlCommand(cmdText, conn);
                    cmd.Parameters.AddWithValue("@ClientId", request.ClientId);
                    cmd.Parameters.AddWithValue("@TourId", request.TourId);
                    cmd.Parameters.AddWithValue("@EmployeeId", (object?)request.EmployeeId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestDate", request.RequestDate);
                    cmd.Parameters.AddWithValue("@Status", request.Status ?? "Оформляется");
                    cmd.Parameters.AddWithValue("@Notes", request.Notes ?? "");
                    cmd.Parameters.AddWithValue("@TotalAmount", request.TotalPrice);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при добавлении заявки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Обновить заявку
        /// </summary>
        public bool UpdateRequest(Request request)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // detect which total column exists in DB
                    string totalCol = null;
                    foreach (var candidate in new[] { "TotalAmount", "TotalPrice", "Общая_стоимость" })
                    {
                        using (var chk = new SqlCommand("SELECT COUNT(1) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Requests' AND COLUMN_NAME = @col", conn))
                        {
                            chk.Parameters.AddWithValue("@col", candidate);
                            var obj = chk.ExecuteScalar();
                            if (obj != null && int.TryParse(obj.ToString(), out int cnt) && cnt > 0)
                            {
                                totalCol = candidate;
                                break;
                            }
                        }
                    }

                    if (totalCol == null) totalCol = "TotalPrice"; // fallback

                    // build update statement including RequestDate and total column
                    var cmdText = $@"UPDATE Requests
                          SET ClientID = @ClientId, TourID = @TourId, EmployeeID = @EmployeeId,
                              RequestDate = @RequestDate, Status = @Status, Notes = @Notes, [{totalCol}] = @TotalAmount
                          WHERE RequestID = @RequestId";

                    var cmd = new SqlCommand(cmdText, conn);
                    cmd.Parameters.AddWithValue("@RequestId", request.RequestId);
                    cmd.Parameters.AddWithValue("@ClientId", request.ClientId);
                    cmd.Parameters.AddWithValue("@TourId", request.TourId);
                    cmd.Parameters.AddWithValue("@EmployeeId", (object?)request.EmployeeId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestDate", request.RequestDate == DateTime.MinValue ? DateTime.Now : request.RequestDate);
                    cmd.Parameters.AddWithValue("@Status", request.Status ?? "Оформляется");
                    cmd.Parameters.AddWithValue("@Notes", request.Notes ?? "");
                    cmd.Parameters.AddWithValue("@TotalAmount", request.TotalPrice);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при обновлении заявки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Обновить статус заявки
        /// </summary>
        public bool UpdateRequestStatus(int requestId, string newStatus)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "UPDATE Requests SET Status = @Status WHERE RequestID = @RequestId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@RequestId", requestId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при обновлении статуса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Вспомогательный метод для маппинга
        /// </summary>
        private Request MapReaderToRequest(SqlDataReader reader)
        {
            decimal SafeGetDecimal(string col)
            {
                try
                {
                    var ordinal = reader.GetOrdinal(col);
                    if (reader.IsDBNull(ordinal)) return 0m;
                    var val = reader.GetValue(ordinal);
                    if (val == null) return 0m;
                    if (val is decimal d) return d;
                    if (decimal.TryParse(val.ToString(), out var parsed)) return parsed;
                    return 0m;
                }
                catch
                {
                    return 0m;
                }
            }

            string SafeGetString(string col)
            {
                try
                {
                    return reader[col] == DBNull.Value ? "" : reader[col].ToString() ?? "";
                }
                catch
                {
                    return "";
                }
            }

            int SafeGetInt(string col)
            {
                try
                {
                    return reader[col] == DBNull.Value ? 0 : Convert.ToInt32(reader[col]);
                }
                catch
                {
                    return 0;
                }
            }

            DateTime SafeGetDate(string col)
            {
                try
                {
                    return reader[col] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader[col]);
                }
                catch
                {
                    return DateTime.MinValue;
                }
            }

            // Use SafeGet helpers consistently to avoid exceptions when columns are missing or null.
            var statusValue = SafeGetString("Status");
            var employeeValue = SafeGetInt("EmployeeID");
            // detect column name for total amount
            string[] totalCandidates = new[] { "TotalPrice", "TotalAmount", "Общая_стоимость" };
            string foundTotal = null;
            foreach (var c in totalCandidates)
            {
                if (ColumnExists(reader, c))
                {
                    foundTotal = c;
                    break;
                }
            }

            var totalVal = foundTotal != null ? SafeGetDecimal(foundTotal) : 0m;

            return new Request
            {
                RequestId = SafeGetInt("RequestID"),
                RequestDate = SafeGetDate("RequestDate"),
                ClientId = SafeGetInt("ClientID"),
                TourId = SafeGetInt("TourID"),
                EmployeeId = employeeValue == 0 ? null : (int?)employeeValue,
                Status = string.IsNullOrEmpty(statusValue) ? "Оформляется" : statusValue,
                TotalPrice = totalVal,
                Notes = SafeGetString("Notes")
            };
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
    }

    /// <summary>
    /// Модель заявки на тур
    /// </summary>
    public class Request
    {
        public int RequestId { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public int ClientId { get; set; }
        public int TourId { get; set; }
        public int? EmployeeId { get; set; }
        public string Status { get; set; } = "Оформляется";
        public decimal TotalPrice { get; set; }
            // alias to match DB column name TotalAmount / Общая_стоимость
            public decimal TotalAmount { get => TotalPrice; set => TotalPrice = value; }
        public string Notes { get; set; } = "";

        public string StatusDisplay => Status switch
        {
            "Оформляется" => "🔄 Оформляется",
            "Подтверждена" => "✅ Подтверждена",
            "Отменена" => "❌ Отменена",
            "Завершена" => "🎉 Завершена",
            _ => Status
        };
    }
}
