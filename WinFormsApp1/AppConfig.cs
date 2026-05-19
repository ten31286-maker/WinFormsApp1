namespace WinFormsApp1
{
    /// <summary>
    /// Класс конфигурации приложения
    /// </summary>
    public static class AppConfig
    {
        /// <summary>
        /// Строка подключения к SQL Server
        /// 
        /// Форматы:
        /// 1. Windows Auth:  Server=.;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;
        /// 2. SQL Auth:      Server=localhost;Database=TravelAgency;User Id=sa;Password=Pass123;TrustServerCertificate=true;
        /// 3. По IP:         Server=192.168.1.100;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;
        /// 
        /// ⚠️ ВАЖНО:
        /// - Замените имя сервера на свое
        /// - Если используете SQL Authentication, замените пароль
        /// - Убедитесь, что база данных создана (запустите Database_Setup.sql)
        /// - Для production используйте переменные окружения
        /// </summary>
        public const string ConnectionString = "Server=.;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;";

        // Альтернативный формат с именем пользователя и паролем:
        // public const string ConnectionString = "Server=localhost;Database=TravelAgency;User Id=sa;Password=YourPassword;TrustServerCertificate=true;";

        /// <summary>
        /// Проверить подключение к БД
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = new Microsoft.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
