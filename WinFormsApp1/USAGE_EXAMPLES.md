# 📚 ПРИМЕРЫ ИСПОЛЬЗОВАНИЯ REPOSITORY

## 🔐 UserRepository - Примеры

### Пример 1: Проверить логин пользователя
```csharp
var repository = new UserRepository();

// Попытаться войти
var user = repository.GetUserByCredentials("admin", "admin123");

if (user != null)
{
    MessageBox.Show($"✅ Вход успешен! Роль: {user.Role}");
    SessionManager.SetSession(user.UserId, user.Username, user.Role, user.Email);
    repository.UpdateLastLogin(user.UserId);
}
else
{
    MessageBox.Show("❌ Неверный логин или пароль");
}
```

### Пример 2: Получить всех активных пользователей
```csharp
var repository = new UserRepository();
var users = repository.GetAllActiveUsers();

foreach (var user in users)
{
    MessageBox.Show($"👤 {user.FirstName} {user.LastName} ({user.Role})");
}
```

### Пример 3: Проверить, существует ли логин
```csharp
var repository = new UserRepository();

if (repository.UsernameExists("admin"))
{
    MessageBox.Show("Этот логин уже занят!");
}
```

---

## ✈️ TourRepository - Примеры

### Пример 1: Добавить новый тур ✨ ГЛАВНЫЙ
```csharp
var repository = new TourRepository();

bool success = repository.AddTour(
    tourName: "Мальта - рай на земле",
    country: "Мальта",
    city: "Валлетта",
    duration: 5,
    price: 72000,
    description: "Красивый тур по острову Мальта",
    isHot: true,
    discountPercent: 10,
    availablePlaces: 15
);

if (success)
{
    MessageBox.Show("✅ Тур добавлен!");
}
else
{
    MessageBox.Show("❌ Ошибка при добавлении");
}
```

### Пример 2: Получить все туры
```csharp
var repository = new TourRepository();
var tours = repository.GetAllTours();

foreach (var tour in tours)
{
    MessageBox.Show($"✈️ {tour.TourName} ({tour.Country}) - {tour.Price}₽");
}
```

### Пример 3: Получить горящие туры
```csharp
var repository = new TourRepository();
var hotTours = repository.GetHotTours();

foreach (var tour in hotTours)
{
    decimal discountedPrice = tour.GetDiscountedPrice();
    MessageBox.Show($"🔥 {tour.TourName}\n" +
                    $"Скидка: {tour.DiscountPercent}%\n" +
                    $"Была: {tour.Price}₽\n" +
                    $"Стала: {discountedPrice}₽");
}
```

### Пример 4: Найти туры по стране
```csharp
var repository = new TourRepository();
var italyTours = repository.GetToursByCountry("Италия");

MessageBox.Show($"Найдено {italyTours.Count} туров в Италию");
```

### Пример 5: Обновить тур
```csharp
var repository = new TourRepository();

bool success = repository.UpdateTour(
    tourId: 1,
    tourName: "Обновленный Рим",
    country: "Италия",
    city: "Рим",
    duration: 8,
    price: 98000,
    description: "Еще лучше!",
    isHot: true,
    discountPercent: 15,
    availablePlaces: 10
);
```

### Пример 6: Удалить тур
```csharp
var repository = new TourRepository();

bool success = repository.DeleteTour(tourId: 1);

if (success)
{
    MessageBox.Show("Тур удален");
}
```

---

## 👥 ClientRepository - Примеры

### Пример 1: Добавить нового клиента
```csharp
var repository = new ClientRepository();

var newClient = new Client
{
    FirstName = "Иван",
    LastName = "Петров",
    Patronymic = "Сергеевич",
    Phone = "+79991234567",
    Email = "ivan@mail.ru",
    BirthDate = new DateTime(1990, 5, 15),
    Passport = "1234 567890",
    Address = "Москва, ул. Тверская 1",
    IsActive = true
};

bool success = repository.AddClient(newClient);
```

### Пример 2: Получить всех клиентов
```csharp
var repository = new ClientRepository();
var clients = repository.GetAllClients();

foreach (var client in clients)
{
    MessageBox.Show($"👤 {client.FullName}\n📞 {client.Phone}\n📧 {client.Email}");
}
```

### Пример 3: Обновить клиента
```csharp
var repository = new ClientRepository();

var client = repository.GetAllClients().FirstOrDefault();
if (client != null)
{
    client.Email = "newemail@mail.ru";
    client.Phone = "+79999999999";
    repository.UpdateClient(client);
}
```

---

## 📋 RequestRepository - Примеры

### Пример 1: Добавить новую заявку
```csharp
var repository = new RequestRepository();

var request = new Request
{
    ClientId = 1,
    TourId = 2,
    EmployeeId = 2,
    Status = "Оформляется",
    TotalPrice = 87000,
    Notes = "На двоих с детьми"
};

bool success = repository.AddRequest(request);
```

### Пример 2: Получить заявки клиента
```csharp
var repository = new RequestRepository();
var clientRequests = repository.GetRequestsByClient(clientId: 1);

MessageBox.Show($"У клиента {clientRequests.Count} заявок");
```

### Пример 3: Изменить статус заявки
```csharp
var repository = new RequestRepository();

bool success = repository.UpdateRequestStatus(
    requestId: 1,
    newStatus: "Подтверждена"
);
```

---

## 💳 PaymentRepository - Примеры

### Пример 1: Добавить платеж
```csharp
var repository = new PaymentRepository();

var payment = new Payment
{
    Amount = 50000,
    Method = "Карта",
    RequestId = 1,
    Notes = "Первый взнос 50%"
};

bool success = repository.AddPayment(payment);
```

### Пример 2: Получить платежи по заявке
```csharp
var repository = new PaymentRepository();
var payments = repository.GetPaymentsByRequest(requestId: 1);

decimal total = payments.Sum(p => p.Amount);
MessageBox.Show($"Всего оплачено: {total}₽");
```

### Пример 3: Получить общую сумму платежей
```csharp
var repository = new PaymentRepository();
decimal totalPaid = repository.GetTotalPaymentsByRequest(requestId: 1);

MessageBox.Show($"Оплачено: {totalPaid}₽ из договора");
```

---

## 📌 В FORM3 (Добавить тур)

```csharp
using WinFormsApp1.DAL;

public partial class Form3 : Form
{
    private readonly TourRepository _tourRepository = new TourRepository();

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (ValidateForm())
        {
            bool success = _tourRepository.AddTour(
                tourName: txtTourName.Text.Trim(),
                country: txtCountry.Text.Trim(),
                city: txtCity.Text.Trim(),
                duration: (int)numDuration.Value,
                price: numPrice.Value,
                description: rtbDescription.Text.Trim()
            );

            if (success)
            {
                MessageBox.Show("✅ Тур успешно добавлен!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
```

---

## 📌 В FORM1 (Вход)

```csharp
using WinFormsApp1.DAL;

public partial class Form1 : Form
{
    private readonly UserRepository _userRepository = new UserRepository();

    private void BtnLogin_Click(object sender, EventArgs e)
    {
        string username = txtLogin.Text.Trim();
        string password = txtPassword.Text.Trim();

        var user = _userRepository.GetUserByCredentials(username, password);

        if (user != null)
        {
            SessionManager.SetSession(user.UserId, user.Username, user.Role, user.Email);
            _userRepository.UpdateLastLogin(user.UserId);
            
            MessageBox.Show($"✅ Добро пожаловать, {user.FirstName}!", "Успех", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
        else
        {
            MessageBox.Show("❌ Неверный логин или пароль", "Ошибка", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
```

---

## 🔄 Использование в DataGridView

### Пример: Загрузить туры в таблицу

```csharp
private void LoadTours()
{
    var repository = new TourRepository();
    var tours = repository.GetAllTours();

    // Очистить таблицу
    dataGridViewTours.DataSource = null;

    // Создать список для отображения
    var displayList = tours.Select(t => new
    {
        ID = t.TourId,
        Название = t.TourName,
        Страна = t.Country,
        Город = t.City,
        Дни = t.Duration,
        Цена = $"{t.Price}₽",
        Скидка = t.DiscountPercent > 0 ? $"{t.DiscountPercent}%" : "-",
        Гор = t.IsHot ? "🔥" : ""
    }).ToList();

    dataGridViewTours.DataSource = displayList;
}
```

---

## ✅ ПРАВИЛА ИСПОЛЬЗОВАНИЯ

1. **Всегда создавайте новый Repository в конструкторе формы**
```csharp
private readonly TourRepository _repository = new TourRepository();
```

2. **Проверяйте результаты операций**
```csharp
if (success)
{
    // Успешно
}
else
{
    // Ошибка
}
```

3. **Используйте try-catch при необходимости**
```csharp
try
{
    var user = _repository.GetUserByCredentials(username, password);
}
catch (Exception ex)
{
    MessageBox.Show($"Ошибка: {ex.Message}");
}
```

4. **Обрабатывайте null результаты**
```csharp
var user = _repository.GetUserById(id);
if (user != null)
{
    // Работать с пользователем
}
```

---

## 🎉 ГОТОВО!

Теперь вы знаете как использовать все Repository классы! 🚀
