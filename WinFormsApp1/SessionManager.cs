namespace WinFormsApp1
{
    /// <summary>
    /// Класс для управления сессией текущего пользователя
    /// </summary>
    public static class SessionManager
    {
        public static int? UserId { get; set; }
        public static string? Username { get; set; }
        public static string? UserRole { get; set; }
        public static string? UserEmail { get; set; }

        /// <summary>
        /// Проверяет, авторизован ли текущий пользователь
        /// </summary>
        public static bool IsAuthenticated => UserId.HasValue && !string.IsNullOrEmpty(Username);

        /// <summary>
        /// Проверяет, имеет ли пользователь роль администратора
        /// </summary>
        public static bool IsAdmin => UserRole == "Admin";

        /// <summary>
        /// Установить сессию пользователя
        /// </summary>
        public static void SetSession(int userId, string username, string role, string email)
        {
            UserId = userId;
            Username = username;
            UserRole = role;
            UserEmail = email;
        }

        /// <summary>
        /// Очистить сессию (выход)
        /// </summary>
        public static void ClearSession()
        {
            UserId = null;
            Username = null;
            UserRole = null;
            UserEmail = null;
        }
    }
}
