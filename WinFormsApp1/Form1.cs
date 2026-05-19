namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyDesign();
        }

        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);

            // Стиль TextBox
            DesignHelper.StyleTextBox(txtLogin);
            DesignHelper.StyleTextBox(txtPassword);

            // Стиль кнопок
            DesignHelper.StyleButton(btnLogin, ButtonType.Primary);
            DesignHelper.StyleButton(btnRegister, ButtonType.Info);
            btnRegister.Size = new Size(440, 35);
            btnRegister.Font = new Font("Segoe UI", 9);

            // Стиль карточки
            pnlCard.BackColor = Color.White;
            pnlCard.ShadowEffect();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("❌ Пожалуйста, введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("❌ Пожалуйста, введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Проверка встроенных учетных данных (admin и manager)
            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase) && password == "1234")
            {
                SessionManager.SetSession(1, "admin", "Admin", "admin@travel.ru");
                MessageBox.Show($"✅ Добро пожаловать, Администратор!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var main = new FormMain();
                main.Show();
                this.Hide();
                return;
            }

            if (username.Equals("manager", StringComparison.OrdinalIgnoreCase) && password == "manager123")
            {
                SessionManager.SetSession(2, "manager", "Manager", "manager@travel.ru");
                MessageBox.Show($"✅ Добро пожаловать, Менеджер!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormManager formManager = new FormManager();
                formManager.Show();
                this.Hide();
                return;
            }

            // Проверка в БД для обычных пользователей (зарегистрированные через Form7)
            string? authMessage = null;
            var user = AuthService.Authenticate(username, password, out authMessage);

            if (user != null)
            {
                // успешный вход
                SessionManager.SetSession(user.UserId, user.Username, user.Role, user.Email);
                MessageBox.Show($"✅ Добро пожаловать, {user.Username}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (user.Role == "User")
                {
                    FormUser formUser = new FormUser();
                    formUser.Show();
                    this.Hide();
                }
                else if (user.Role == "Manager")
                {
                    FormManager formManager = new FormManager();
                    formManager.Show();
                    this.Hide();
                }
                else // Admin
                {
                    // show simplified main menu for admin
                    FormMain formMain = new FormMain();
                    formMain.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show($"❌ {authMessage ?? "Неверный логин или пароль."}", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateCredentials(string username, string password)
        {
            // Администратор или менеджер
            return (username == "admin" && password == "1234") ||
                   (username == "manager" && password == "manager123");
        }

        private UserLoginInfo? AuthenticateUserFromDatabase(string username, string password)
        {
            try
            {
                using (var connection = new Microsoft.Data.SqlClient.SqlConnection(AppConfig.ConnectionString))
                {
                    connection.Open();
                    // ensure Users table exists
                    using (var chk = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(1) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo'", connection))
                    {
                        var obj = chk.ExecuteScalar();
                        if (obj == null || !int.TryParse(obj.ToString(), out int cnt) || cnt == 0)
                        {
                            MessageBox.Show("Таблица Users не найдена. Запустите Database_Setup.sql и проверьте строку подключения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return null;
                        }
                    }

                    var command = new Microsoft.Data.SqlClient.SqlCommand(
                        "SELECT UserID, Username, Password, Email, Role, IsActive FROM dbo.Users WHERE LOWER(Username) = LOWER(@Username)",
                        connection
                    );
                    command.Parameters.AddWithValue("@Username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool isActive = (bool)reader["IsActive"];
                            if (!isActive)
                            {
                                MessageBox.Show("❌ Ваш аккаунт деактивирован. Обратитесь к администратору.", 
                                              "Аккаунт деактивирован", 
                                              MessageBoxButtons.OK, 
                                              MessageBoxIcon.Warning);
                                return null;
                            }

                            string storedHash = reader["Password"].ToString() ?? "";

                            // Проверяем пароль с использованием хеша
                            if (PasswordHasher.VerifyPassword(password, storedHash))
                            {
                                return new UserLoginInfo
                                {
                                    UserId = (int)reader["UserID"],
                                    Username = reader["Username"].ToString() ?? "",
                                    Email = reader["Email"].ToString() ?? "",
                                    Role = reader["Role"].ToString() ?? "User"
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Таблица Users не найдена. Запустите Database_Setup.sql и проверьте строку подключения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"❌ Ошибка при проверке учетных данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return null;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var form7 = new Form7();
            form7.ShowDialog();
        }
    }

    /// <summary>
    /// Модель для информации о входе пользователя
    /// </summary>
    public class UserLoginInfo
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "User";
    }
}
