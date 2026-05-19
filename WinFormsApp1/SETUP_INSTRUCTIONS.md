# 📋 Инструкция по настройке приложения Турагентство

## 1️⃣ Установка строки подключения

### Местоположение конфигурации
Файл: `WinFormsApp1/AppConfig.cs`

### Варианты строк подключения

#### Вариант A: Windows Authentication (Интегрированная безопасность)
```csharp
public const string ConnectionString = "Server=.;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;";
```

- `Server=.` - локальный сервер
- `Server=COMPUTER_NAME` - если SQL Server на другом компьютере
- `Server=192.168.1.100` - по IP адресу

#### Вариант B: SQL Server Authentication (Логин/Пароль)
```csharp
public const string ConnectionString = "Server=localhost;Database=TravelAgency;User Id=sa;Password=YourPassword;TrustServerCertificate=true;";
```

#### Вариант C: С указанием портом
```csharp
public const string ConnectionString = "Server=localhost,1433;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;";
```

---

## 2️⃣ Создание базы данных

### Способ 1: Через SQL Server Management Studio

1. Откройте **SQL Server Management Studio**
2. Подключитесь к своему SQL Server
3. Откройте файл `Database_Setup.sql` (находится в папке проекта)
4. Нажмите **Execute** (F5)

### Способ 2: Через командную строку

```powershell
sqlcmd -S localhost -U sa -P YourPassword -i "C:\path\to\Database_Setup.sql"
```

---

## 3️⃣ Проверка подключения

В коде используется метод для проверки подключения:

```csharp
if (AppConfig.TestConnection())
{
    // Подключение успешно
}
else
{
    // Ошибка подключения
}
```

---

## 4️⃣ Учетные данные для тестирования

### Администратор
- **Логин:** admin
- **Пароль:** admin123
- **Роль:** Admin

### Обычный пользователь
- **Логин:** user1
- **Пароль:** user123
- **Роль:** User

---

## 5️⃣ Структура базы данных

### Таблица Users
- UserID (Primary Key)
- Username (Unique)
- Password
- Email
- FirstName, LastName
- Phone
- Role (Admin/User)
- CreatedAt, IsActive

### Таблица Tours
- TourID (Primary Key)
- TourName, Country, City
- Description
- Days, Price
- MaxParticipants, CurrentParticipants
- StartDate, EndDate
- IsHot (Горящий тур)
- IsDeleted

### Таблица Bookings
- BookingID (Primary Key)
- UserID (Foreign Key)
- TourID (Foreign Key)
- BookingDate, StartDate
- Status (Pending/Confirmed/Cancelled)
- TotalPrice, NumberOfPersons

### Таблица Reviews
- ReviewID (Primary Key)
- TourID (Foreign Key)
- UserID (Foreign Key)
- Rating (1-5)
- Comment, CreatedAt

### Таблица Favorites
- FavoriteID (Primary Key)
- UserID (Foreign Key)
- TourID (Foreign Key)

---

## 6️⃣ Часто встречаемые проблемы

### ❌ "Формат строки инициализации не соответствует спецификации"
**Решение:**
- Проверьте синтаксис строки подключения в `AppConfig.cs`
- Убедитесь, что в конце строки стоит `;`
- Используйте правильный формат для вашей версии SQL Server

### ❌ "Cannot open database 'TravelAgency'"
**Решение:**
- Запустите скрипт `Database_Setup.sql`
- Убедитесь, что указана правильная БД в строке подключения

### ❌ "Login failed for user"
**Решение:**
- Если используете SQL Authentication, проверьте логин и пароль
- Убедитесь, что пользователь имеет права на БД
- Используйте Windows Authentication если возможно (безопаснее)

### ❌ "Cannot connect to server"
**Решение:**
- Проверьте, что SQL Server запущен
- Убедитесь в правильности имени сервера/хоста
- Проверьте сетевое подключение
- Отключите файрвол если необходимо

---

## 7️⃣ Безопасность

⚠️ **ВАЖНО:**
- **Никогда** не коммитьте учетные данные в GitHub
- Используйте Windows Authentication где возможно
- Для паролей в БД используйте хеширование (bcrypt, SHA256)
- В production используйте шифрование и переменные окружения

---

## 8️⃣ Резервная копия БД

### Резервная копия через Management Studio
1. Правый клик на БД → Tasks → Back Up...
2. Выберите путь для сохранения
3. Нажмите OK

### Восстановление БД
1. Правый клик на БД → Restore Database...
2. Выберите файл резервной копии
3. Нажмите OK

---

## 🚀 Готово!

После выполнения этих шагов приложение готово к использованию:
1. ✅ Строка подключения настроена
2. ✅ База данных создана
3. ✅ Тестовые данные добавлены
4. ✅ Готово к запуску приложения

**Запустите приложение и введите учетные данные:**
- Логин: `admin` / Пароль: `admin123`
- Логин: `user1` / Пароль: `user123`
