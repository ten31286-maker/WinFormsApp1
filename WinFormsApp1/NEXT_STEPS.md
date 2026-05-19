# 🚀 СЛЕДУЮЩИЕ ШАГИ - ИНТЕГРАЦИЯ БД С ПРИЛОЖЕНИЕМ

## 📍 ГДЕ МЫ НАХОДИМСЯ:

✅ **ГОТОВО:**
- SQL скрипт БД полностью готов
- Все таблицы созданы
- Тестовые данные добавлены
- Документация написана

**ДАЛЕЕ:**
- Интеграция БД с C# кодом
- Создание слоя доступа к данным (DAL)
- Подключение форм к БД
- Тестирование функционала

---

## 📋 ПЛАН РАБОТ:

### ЭТАП 1: ПОДГОТОВКА (10 минут)
```
1. ✅ Выполнить Database_Setup.sql
2. ✅ Проверить подключение в AppConfig.cs
3. 📝 Создать классы для работы с БД
```

### ЭТАП 2: СОЗДАНИЕ DAL (Data Access Layer) (30 минут)
```
1. 📝 UserRepository.cs - работа с пользователями
2. 📝 TourRepository.cs - работа с турами
3. 📝 ClientRepository.cs - работа с клиентами
4. 📝 RequestRepository.cs - работа с заявками
5. 📝 PaymentRepository.cs - работа с платежами
```

### ЭТАП 3: ИНТЕГРАЦИЯ ФОРМ (1 час)
```
1. 🔄 Form1.cs (Вход) → проверка пользователя в БД
2. 🔄 Form2.cs (Главная) → загрузка туров из БД
3. 🔄 Форма редактирования → сохранение в БД
4. 🔄 Форма заявок → создание заявок в БД
```

### ЭТАП 4: ТЕСТИРОВАНИЕ (30 минут)
```
1. 🧪 Проверить вход
2. 🧪 Проверить загрузку туров
3. 🧪 Проверить создание заявок
4. 🧪 Проверить ошибки
```

---

## 🔧 ЭТАП 1: ПОДГОТОВКА (ЧТО ДЕЛАТЬ СЕЙЧАС)

### Шаг 1.1: Выполнить SQL скрипт

```powershell
# Откройте PowerShell в папке проекта
cd C:\Users\Д\source\repos\WinFormsApp1

# Выполните скрипт
sqlcmd -S localhost -i Database_Setup.sql
```

**Ожидаемый результат:**
```
✅ База данных TravelAgency создана
✅ Таблица Users создана
✅ Таблица Clients создана
✅ ... и т.д. (7 таблиц)
✅ СКРИПТ УСПЕШНО ЗАВЕРШЕН!
```

### Шаг 1.2: Проверить AppConfig.cs

Откройте файл и убедитесь:
```csharp
public const string ConnectionString = 
    "Server=.;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;";
```

**Если используете SQL Server Authentication:**
```csharp
public const string ConnectionString = 
    "Server=.;Database=TravelAgency;User Id=sa;Password=YourPassword;TrustServerCertificate=true;";
```

---

## 📝 ЭТАП 2: СОЗДАНИЕ DAL (Data Access Layer)

### Что это такое?

DAL - это слой для работы с базой данных. Каждый класс Repository отвечает за одну таблицу БД.

**Структура:**
```
WinFormsApp1/
├── DAL/
│   ├── UserRepository.cs       ← Users
│   ├── TourRepository.cs       ← Tours
│   ├── ClientRepository.cs     ← Clients
│   ├── RequestRepository.cs    ← Requests
│   ├── PaymentRepository.cs    ← Payments
│   └── ReviewRepository.cs     ← Reviews
├── Models/
│   ├── User.cs
│   ├── Tour.cs
│   ├── Client.cs
│   └── ...
```

### Шаг 2.1: Создать папку DAL

```csharp
// В решении: Правый клик → Add → New Folder → DAL
```

### Шаг 2.2: Создать Model классы

Сначала нужны классы для представления данных:

**Models/User.cs:**
```csharp
namespace WinFormsApp1.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; } // Admin, Manager, User
        public bool IsActive { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
```

**Models/Tour.cs:**
```csharp
namespace WinFormsApp1.Models
{
    public class Tour
    {
        public int TourID { get; set; }
        public string TourName { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool IsHot { get; set; }
        public decimal DiscountPercent { get; set; }
        public int AvailablePlaces { get; set; }
    }
}
```

**Models/Client.cs:**
```csharp
namespace WinFormsApp1.Models
{
    public class Client
    {
        public int ClientID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Passport { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }
}
```

### Шаг 2.3: Создать Repository классы

**DAL/UserRepository.cs:**
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WinFormsApp1.Models;

namespace WinFormsApp1.DAL
{
    public class UserRepository
    {
        private readonly string _connectionString = AppConfig.ConnectionString;

        // Получить пользователя по логину и пароли
        public User GetUserByCredentials(string username, string password)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM Users WHERE Username = @Username AND Password = @Password",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = (int)reader["UserID"],
                                Username = reader["Username"].ToString(),
                                Password = reader["Password"].ToString(),
                                Email = reader["Email"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Role = reader["Role"].ToString(),
                                IsActive = (bool)reader["IsActive"],
                                LastLoginDate = reader["LastLoginDate"] == DBNull.Value 
                                    ? null 
                                    : (DateTime?)reader["LastLoginDate"],
                                CreatedAt = (DateTime)reader["CreatedAt"]
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении пользователя: {ex.Message}");
            }

            return null;
        }

        // Получить пользователя по ID
        public User GetUserById(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE UserID = @UserID", conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = (int)reader["UserID"],
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            return null;
        }

        // Получить всех пользователей
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE IsActive = 1", conn);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserID = (int)reader["UserID"],
                                Username = reader["Username"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Role = reader["Role"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке пользователей: {ex.Message}");
            }

            return users;
        }

        // Обновить время последнего входа
        public void UpdateLastLogin(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserID = @UserID",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении времени входа: {ex.Message}");
            }
        }
    }
}
```

**DAL/TourRepository.cs:**
```csharp
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WinFormsApp1.Models;

namespace WinFormsApp1.DAL
{
    public class TourRepository
    {
        private readonly string _connectionString = AppConfig.ConnectionString;

        // Получить все туры
        public List<Tour> GetAllTours()
        {
            List<Tour> tours = new List<Tour>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Tours", conn);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourID = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString(),
                                Country = reader["Country"].ToString(),
                                City = reader["City"].ToString(),
                                Duration = (int)reader["Duration"],
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString(),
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
                MessageBox.Show($"Ошибка при загрузке туров: {ex.Message}");
            }

            return tours;
        }

        // Получить горящие туры
        public List<Tour> GetHotTours()
        {
            List<Tour> tours = new List<Tour>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM Tours WHERE IsHot = 1 ORDER BY Price DESC",
                        conn
                    );
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourID = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString(),
                                Country = reader["Country"].ToString(),
                                City = reader["City"].ToString(),
                                Duration = (int)reader["Duration"],
                                Price = (decimal)reader["Price"],
                                IsHot = true,
                                DiscountPercent = (decimal)reader["DiscountPercent"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            return tours;
        }

        // Получить тур по ID
        public Tour GetTourById(int tourId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Tours WHERE TourID = @TourID", conn);
                    cmd.Parameters.AddWithValue("@TourID", tourId);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Tour
                            {
                                TourID = (int)reader["TourID"],
                                TourName = reader["TourName"].ToString(),
                                Country = reader["Country"].ToString(),
                                City = reader["City"].ToString(),
                                Duration = (int)reader["Duration"],
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString(),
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
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            return null;
        }
    }
}
```

---

## 🔄 ЭТАП 3: ИНТЕГРАЦИЯ ФОРМ

### Шаг 3.1: Обновить Form1.cs (Форма входа)

```csharp
using System;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private UserRepository _userRepository = new UserRepository();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            // Получить пользователя из БД
            var user = _userRepository.GetUserByCredentials(username, password);

            if (user != null)
            {
                // Сохранить пользователя в SessionManager
                SessionManager.CurrentUser = user;
                SessionManager.IsAuthenticated = true;

                // Обновить время последнего входа
                _userRepository.UpdateLastLogin(user.UserID);

                // Открыть главную форму
                Form2 mainForm = new Form2();
                mainForm.Show();

                // Закрыть форму входа
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
```

### Шаг 3.2: Обновить Form2.cs (Главная форма)

```csharp
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WinFormsApp1.DAL;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        private TourRepository _tourRepository = new TourRepository();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Установить привет пользователю
            SetWelcomeMessage();

            // Загрузить туры
            LoadTours();
        }

        private void SetWelcomeMessage()
        {
            if (SessionManager.IsAuthenticated)
            {
                string userName = SessionManager.CurrentUser.FirstName;
                string role = SessionManager.CurrentUser.Role;
                
                // Установить текст в лейбл (если есть)
                // lblWelcome.Text = $"Добро пожаловать, {userName}! ({role})";
            }
        }

        private void LoadTours()
        {
            try
            {
                List<Tour> tours = _tourRepository.GetAllTours();

                // Очистить существующие элементы
                // flowLayoutPanel1.Controls.Clear();

                // Добавить туры
                foreach (var tour in tours)
                {
                    // Создать визуальный элемент для каждого тура
                    // Это зависит от вашей формы (DataGridView, FlowLayoutPanel и т.д.)
                    
                    // Пример для DataGridView:
                    // dataGridView1.Rows.Add(tour.TourID, tour.TourName, tour.Country, tour.Price, tour.IsHot ? "Да" : "Нет");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке туров: {ex.Message}");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            SessionManager.IsAuthenticated = false;
            SessionManager.CurrentUser = null;

            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
    }
}
```

---

## 🧪 ЭТАП 4: ТЕСТИРОВАНИЕ

### Тест 1: Проверить вход
```
1. Запустите приложение (F5)
2. Введите: admin / admin123
3. Нажмите "Вход"
4. ✅ Должна открыться главная форма
```

### Тест 2: Проверить загрузку туров
```
1. На главной форме должны отображаться 3 тура:
   - Римские каникулы
   - Париж романтик
   - Стамбул сказка
2. ✅ Все туры из БД должны загрузиться
```

### Тест 3: Проверить ошибки
```
1. Откройте Output панель (View → Output)
2. Если ошибки - посмотрите сообщение
3. Проверьте подключение к БД
4. Убедитесь, что БД создана
```

---

## 📚 ДОПОЛНИТЕЛЬНЫЕ REPOSITORY КЛАССЫ

### DAL/ClientRepository.cs:
```csharp
// Аналогично UserRepository
// Методы:
// - GetAllClients()
// - GetClientById(int clientId)
// - AddClient(Client client)
// - UpdateClient(Client client)
// - DeleteClient(int clientId)
```

### DAL/RequestRepository.cs:
```csharp
// Работа с заявками
// Методы:
// - GetRequestsByClient(int clientId)
// - GetRequestsByEmployee(int employeeId)
// - AddRequest(Request request)
// - UpdateRequestStatus(int requestId, string status)
// - GetAllRequests()
```

### DAL/PaymentRepository.cs:
```csharp
// Работа с платежами
// Методы:
// - GetPaymentsByRequest(int requestId)
// - AddPayment(Payment payment)
// - GetAllPayments()
```

---

## ✅ ЧЕКЛИСТ ИНТЕГРАЦИИ:

- [ ] БД создана и работает (Database_Setup.sql выполнен)
- [ ] AppConfig.cs настроен правильно
- [ ] Созданы Model классы (User, Tour, Client и т.д.)
- [ ] Создан UserRepository
- [ ] Создан TourRepository
- [ ] Обновлена Form1 (вход)
- [ ] Обновлена Form2 (главная форма)
- [ ] Приложение компилируется без ошибок
- [ ] Тест входа пройден
- [ ] Тест загрузки туров пройден

---

## 🎯 РЕЗУЛЬТАТ ПОСЛЕ ИНТЕГРАЦИИ:

✅ Приложение подключено к БД  
✅ Вход работает с реальными пользователями  
✅ Туры загружаются из БД  
✅ Система управления турами готова  
✅ База готова к добавлению новых функций  

---

## 🚀 СЛЕДУЮЩИЕ ФУНКЦИИ ДЛЯ РАЗРАБОТКИ:

1. **Управление клиентами** (добавление, редактирование)
2. **Создание заявок** (бронирование туров)
3. **Управление платежами**
4. **Система отзывов**
5. **Отчеты и статистика**
6. **Поиск и фильтрация туров**

---

**Готовы начинать кодирование?** 💻

Создайте Model классы и Repository, затем обновите формы - и ваше приложение будет работать с реальной БД!
