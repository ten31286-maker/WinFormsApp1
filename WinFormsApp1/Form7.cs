using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            ApplyDesign();
        }

        private void ApplyDesign()
        {
            DesignHelper.StyleForm(this);
            DesignHelper.StyleTextBox(txtUsername);
            DesignHelper.StyleTextBox(txtPassword);
            DesignHelper.StyleTextBox(txtConfirmPassword);
            DesignHelper.StyleTextBox(txtEmail);
            DesignHelper.StyleButton(btnRegister, ButtonType.Success);
            DesignHelper.StyleButton(btnCancel, ButtonType.Danger);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            // Проверка полей на пустоту
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblError.Text = "❌ Пожалуйста, введите логин";
                return;
            }

            if (txtUsername.Text.Length < 3)
            {
                lblError.Text = "❌ Логин должен содержать минимум 3 символа";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "❌ Пожалуйста, введите пароль";
                return;
            }

            // Проверка требований к паролю
            var (isPasswordValid, passwordMessage) = PasswordHasher.ValidatePasswordStrength(txtPassword.Text);
            if (!isPasswordValid)
            {
                lblError.Text = passwordMessage;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                lblError.Text = "❌ Пожалуйста, подтвердите пароль";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblError.Text = "❌ Пожалуйста, введите email";
                return;
            }

            // Проверка формата email
            if (!EmailValidator.IsValidEmail(txtEmail.Text))
            {
                lblError.Text = "❌ Введите корректный email адрес (например: user@example.com)";
                return;
            }

            // Проверка совпадения пароля
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                lblError.Text = "❌ Пароли не совпадают";
                return;
            }

            // Проверка уникальности логина
            if (!IsUsernameUnique(txtUsername.Text))
            {
                lblError.Text = "❌ Этот логин уже зарегистрирован. Придумайте другой";
                return;
            }

            // Проверка уникальности email
            if (!IsEmailUnique(txtEmail.Text))
            {
                lblError.Text = "❌ Этот email уже зарегистрирован";
                return;
            }

            // Добавление пользователя в базу данных
            if (AddUserToDatabase(txtUsername.Text, txtPassword.Text, txtEmail.Text))
            {
                // Сообщение об успехе уже показано в AddUserToDatabase
                ClearFormFields();
                this.Close();
            }
            else
            {
                lblError.Text = "❌ Ошибка при регистрации. Пожалуйста, попробуйте снова";
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool IsUsernameUnique(string username)
        {
            try
            {
                using (var connection = new SqlConnection(AppConfig.ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE LOWER(Username) = LOWER(@Username)", connection);
                    command.Parameters.AddWithValue("@Username", username.Trim());
                    int count = (int)command.ExecuteScalar();
                    return count == 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при проверке логина: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool IsEmailUnique(string email)
        {
            try
            {
                using (var connection = new SqlConnection(AppConfig.ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE LOWER(Email) = LOWER(@Email)", connection);
                    command.Parameters.AddWithValue("@Email", email.Trim());
                    int count = (int)command.ExecuteScalar();
                    return count == 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при проверке email: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearFormFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtEmail.Clear();
            lblError.Text = string.Empty;
        }

        private bool AddUserToDatabase(string username, string password, string email)
        {
            try
            {
                // Хешируем пароль перед сохранением
                string hashedPassword = PasswordHasher.HashPassword(password);

                using (var connection = new SqlConnection(AppConfig.ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        @"INSERT INTO Users (Username, Password, Email, Role, CreatedAt, IsActive) 
                          VALUES (@Username, @Password, @Email, @Role, GETDATE(), 1)",
                        connection
                    );
                    command.Parameters.AddWithValue("@Username", username.Trim());
                    command.Parameters.AddWithValue("@Password", hashedPassword);
                    command.Parameters.AddWithValue("@Email", email.Trim());
                    command.Parameters.AddWithValue("@Role", "User");

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show(
                            $"✅ Пользователь '{username}' успешно зарегистрирован!\n\n" +
                            $"🔐 Ваш пароль безопасно сохранен в базе данных.\n\n" +
                            $"👤 Логин: {username}\n" +
                            $"📧 Email: {email}\n\n" +
                            $"Теперь вы можете войти в приложение.",
                            "✅ Регистрация успешна",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return true;
                    }

                    return false;
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"❌ Ошибка базы данных: {sqlEx.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при добавлении пользователя: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
