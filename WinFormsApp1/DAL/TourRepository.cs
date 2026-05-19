using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinFormsApp1.DAL
{
    /// <summary>
    /// Repository для работы с турами
    /// </summary>
    public class TourRepository
    {
        private readonly string _connectionString = AppConfig.ConnectionString;

        /// <summary>
        /// Получить все туры
        /// </summary>
        public List<Tour> GetAllTours()
        {
            var tours = new List<Tour>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT TourID, TourName, Country, City, Duration, Price, Description, IsHot, DiscountPercent, AvailablePlaces FROM Tours ORDER BY TourName",
                        conn
                    );

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourId = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString() ?? "",
                                Country = reader["Country"].ToString() ?? "",
                                City = reader["City"].ToString() ?? "",
                                Duration = (int)reader["Duration"],
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString() ?? "",
                                IsHot = (bool)reader["IsHot"],
                                DiscountPercent = (decimal)reader["DiscountPercent"],
                                AvailablePlaces = (int)reader["AvailablePlaces"]
                            });
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"❌ Ошибка базы данных: {sqlEx.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return tours;
        }

        /// <summary>
        /// Получить горящие туры (со скидками)
        /// </summary>
        public List<Tour> GetHotTours()
        {
            var tours = new List<Tour>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT TourID, TourName, Country, City, Duration, Price, Description, IsHot, DiscountPercent, AvailablePlaces FROM Tours WHERE IsHot = 1 ORDER BY DiscountPercent DESC",
                        conn
                    );

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourId = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString() ?? "",
                                Country = reader["Country"].ToString() ?? "",
                                City = reader["City"].ToString() ?? "",
                                Duration = (int)reader["Duration"],  // Используем Duration!
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString() ?? "",
                                IsHot = (bool)reader["IsHot"],
                                DiscountPercent = (decimal)reader["DiscountPercent"],
                                AvailablePlaces = (int)reader["AvailablePlaces"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке горящих туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return tours;
        }

        /// <summary>
        /// Получить тур по ID
        /// </summary>
        public Tour? GetTourById(int tourId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT TourID, TourName, Country, City, Duration, Price, Description, IsHot, DiscountPercent, AvailablePlaces FROM Tours WHERE TourID = @TourId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@TourId", tourId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Tour
                            {
                                TourId = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString() ?? "",
                                Country = reader["Country"].ToString() ?? "",
                                City = reader["City"].ToString() ?? "",
                                Duration = (int)reader["Duration"],  // Правильное имя!
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString() ?? "",
                                IsHot = (bool)reader["IsHot"],
                                DiscountPercent = (decimal)reader["DiscountPercent"],
                                AvailablePlaces = (int)reader["AvailablePlaces"]
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при получении тура: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        /// <summary>
        /// Получить туры по стране
        /// </summary>
        public List<Tour> GetToursByCountry(string country)
        {
            var tours = new List<Tour>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT TourID, TourName, Country, City, Duration, Price, Description, IsHot, DiscountPercent, AvailablePlaces FROM Tours WHERE Country = @Country ORDER BY TourName",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@Country", country ?? "");

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourId = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString() ?? "",
                                Country = reader["Country"].ToString() ?? "",
                                City = reader["City"].ToString() ?? "",
                                Duration = (int)reader["Duration"],
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString() ?? "",
                                IsHot = (bool)reader["IsHot"],
                                DiscountPercent = (decimal)reader["DiscountPercent"],
                                AvailablePlaces = (int)reader["AvailablePlaces"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return tours;
        }

        /// <summary>
        /// Добавить новый тур
        /// </summary>
        public bool AddTour(string tourName, string country, string city, int duration, decimal price, string description, bool isHot = false, decimal discountPercent = 0, int availablePlaces = 10)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        @"INSERT INTO Tours (TourName, Country, City, Duration, Price, Description, IsHot, DiscountPercent, AvailablePlaces)
                          VALUES (@TourName, @Country, @City, @Duration, @Price, @Description, @IsHot, @DiscountPercent, @AvailablePlaces)",
                        conn
                    );

                    cmd.Parameters.AddWithValue("@TourName", tourName ?? "");
                    cmd.Parameters.AddWithValue("@Country", country ?? "");
                    cmd.Parameters.AddWithValue("@City", city ?? "");
                    cmd.Parameters.AddWithValue("@Duration", duration);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Description", description ?? "");
                    cmd.Parameters.AddWithValue("@IsHot", isHot);
                    cmd.Parameters.AddWithValue("@DiscountPercent", discountPercent);
                    cmd.Parameters.AddWithValue("@AvailablePlaces", availablePlaces);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при добавлении тура: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Обновить тур
        /// </summary>
        public bool UpdateTour(int tourId, string tourName, string country, string city, int duration, decimal price, string description, bool isHot, decimal discountPercent, int availablePlaces)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    // build UPDATE statement; include UpdatedAt only if column exists in DB
                    conn.Open();
                    bool hasUpdatedAt = false;
                    try
                    {
                        using var chk = new SqlCommand("SELECT COUNT(1) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Tours' AND COLUMN_NAME = 'UpdatedAt'", conn);
                        var obj = chk.ExecuteScalar();
                        if (obj != null && int.TryParse(obj.ToString(), out int cnt)) hasUpdatedAt = cnt > 0;
                    }
                    catch { hasUpdatedAt = false; }

                    var setUpdatedAt = hasUpdatedAt ? ", UpdatedAt = GETDATE()" : string.Empty;

                    var cmd = new SqlCommand($@"UPDATE Tours 
                          SET TourName = @TourName, Country = @Country, City = @City, Duration = @Duration, 
                              Price = @Price, Description = @Description, IsHot = @IsHot, 
                              DiscountPercent = @DiscountPercent, AvailablePlaces = @AvailablePlaces{setUpdatedAt}
                          WHERE TourID = @TourId", conn);

                    cmd.Parameters.AddWithValue("@TourId", tourId);
                    cmd.Parameters.AddWithValue("@TourName", tourName ?? "");
                    cmd.Parameters.AddWithValue("@Country", country ?? "");
                    cmd.Parameters.AddWithValue("@City", city ?? "");
                    cmd.Parameters.AddWithValue("@Duration", duration);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Description", description ?? "");
                    cmd.Parameters.AddWithValue("@IsHot", isHot);
                    cmd.Parameters.AddWithValue("@DiscountPercent", discountPercent);
                    cmd.Parameters.AddWithValue("@AvailablePlaces", availablePlaces);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при обновлении тура: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        /// <summary>
        /// Проверить наличие связанных заявок
        /// </summary>
        public int GetRequestsCountForTour(int tourId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Requests WHERE TourID = @TourId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@TourId", tourId);

                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при проверке заявок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return -1;
        }

        /// <summary>
        /// Удалить тур (с проверкой связей)
        /// </summary>
        public bool DeleteTour(int tourId)
        {
            try
            {
                // Проверить наличие связанных заявок
                int requestsCount = GetRequestsCountForTour(tourId);

                if (requestsCount < 0)
                {
                    MessageBox.Show("❌ Ошибка при проверке связанных заявок", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (requestsCount > 0)
                {
                    string message = $"❌ Невозможно удалить тур!\n\nНа этот тур есть {requestsCount} активных заявок(и).\n\n" +
                        "Сначала отмените или завершите все заявки по этому туру.";
                    MessageBox.Show(message, "Конфликт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Если нет заявок, удаляем тур
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(
                        "DELETE FROM Tours WHERE TourID = @TourId",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@TourId", tourId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"❌ Ошибка базы данных: {sqlEx.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при удалении тура: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }
    }

    /// <summary>
    /// Модель тура
    /// </summary>
    public class Tour
    {
        public int TourId { get; set; }
        public string TourName { get; set; } = "";
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public int Duration { get; set; }  // ВАЖНО: используем Duration (в дни), не Days!
        public decimal Price { get; set; }
        public string Description { get; set; } = "";
        public bool IsHot { get; set; }
        public decimal DiscountPercent { get; set; }
        public int AvailablePlaces { get; set; }

        /// <summary>
        /// Получить цену с учетом скидки
        /// </summary>
        public decimal GetDiscountedPrice()
        {
            if (DiscountPercent <= 0) return Price;
            return Price * (1 - DiscountPercent / 100);
        }
    }
}
