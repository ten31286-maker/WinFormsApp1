# ✅ ЧЕК-ЛИСТ ПОДГОТОВКИ БД

## 📋 ПЕРЕД ЗАПУСКОМ СКРИПТА:

- [ ] SQL Server установлен
- [ ] SQL Server запущен (services)
- [ ] SQL Server Management Studio установлена или Visual Studio
- [ ] Есть доступ к master базе данных

---

## 🚀 ЗАПУСК СКРИПТА:

### Вариант 1: SQL Server Management Studio (РЕКОМЕНДУЕТСЯ)
```
1. [ ] Откройте SQL Server Management Studio
2. [ ] Подключитесь к серверу (обычно localhost или .)
3. [ ] Откройте файл: Database_Setup.sql
4. [ ] Нажмите Execute (F5)
5. [ ] Дождитесь завершения (5-10 секунд)
```

### Вариант 2: PowerShell
```powershell
# [ ] Откройте PowerShell
# [ ] Перейдите в папку: cd C:\Users\Д\source\repos\WinFormsApp1
# [ ] Выполните: sqlcmd -S localhost -i Database_Setup.sql
# [ ] Дождитесь завершения
```

### Вариант 3: Visual Studio
```
1. [ ] Откройте SQL Server Object Explorer
2. [ ] Expandните SQL Servers → localhost
3. [ ] Правый клик → New Query
4. [ ] Откройте Database_Setup.sql
5. [ ] Нажмите Execute
```

---

## ✔️ ПОСЛЕ ВЫПОЛНЕНИЯ СКРИПТА:

### Проверьте сообщения:
- [ ] "✅ База данных TravelAgency создана"
- [ ] "✅ Таблица Users создана"
- [ ] "✅ Таблица Clients создана"
- [ ] "✅ Таблица Tours создана"
- [ ] "✅ Таблица Requests создана"
- [ ] "✅ Таблица Payments создана"
- [ ] "✅ Таблица Reviews создана"
- [ ] "✅ Таблица Favorites создана"
- [ ] "✅ Пользователи добавлены"
- [ ] "✅ Туры добавлены"
- [ ] "✅ Клиенты добавлены"
- [ ] "✅ Заявки добавлены"
- [ ] "✅ Платежи добавлены"
- [ ] "✅ Отзывы добавлены"
- [ ] "✅ Избранные туры добавлены"

### Результаты должны быть:
- [ ] Users: 3 записи
- [ ] Clients: 3 записи
- [ ] Tours: 3 записи
- [ ] Requests: 3 записи
- [ ] Payments: 2 записи
- [ ] Reviews: 1 запись
- [ ] Favorites: 1 запись

---

## 🔗 ПРОВЕРКА ПОДКЛЮЧЕНИЯ В ПРИЛОЖЕНИИ:

### Файл: WinFormsApp1/AppConfig.cs
```csharp
public const string ConnectionString = 
    "Server=.;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;";
```

- [ ] Проверьте, что `Server=.` соответствует вашему SQL Server
  - `Server=.` - локальный сервер (по умолчанию)
  - `Server=localhost` - альтернативное имя
  - `Server=(local)` - еще один вариант
  - `Server=YOUR_PC_NAME` - по имени компьютера

- [ ] Проверьте, что `Database=TravelAgency` верно

- [ ] Если используете SQL Server Authentication (не Windows):
```csharp
"Server=.;Database=TravelAgency;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

---

## 🎮 ЗАПУСК ПРИЛОЖЕНИЯ:

- [ ] Сохраните изменения (Ctrl+S)
- [ ] Нажмите F5 в Visual Studio
- [ ] Приложение должно запуститься без ошибок
- [ ] Откроется форма входа (LoginForm)

---

## 🔐 ВХОД В ПРИЛОЖЕНИЕ:

### Попробуйте войти как администратор:
- [ ] Логин: `admin`
- [ ] Пароль: `admin123`
- [ ] Нажмите "Вход"
- [ ] Должна открыться главная форма

### Попробуйте войти как менеджер:
- [ ] Логин: `manager`
- [ ] Пароль: `manager123`

### Попробуйте войти как пользователь:
- [ ] Логин: `user`
- [ ] Пароль: `user123`

---

## 🏝️ ПРОВЕРКА ДАННЫХ В ПРИЛОЖЕНИИ:

### После входа как admin/manager:
- [ ] Откройте главную форму (Form2)
- [ ] Должны отображаться 3 тура:
  - "Римские каникулы" (Италия, 95000 руб)
  - "Париж романтик" (Франция, 87000 руб) - горящий
  - "Стамбул сказка" (Турция, 65000 руб) - горящий

### Проверьте гроящие туры:
- [ ] Откройте форму "Горящие туры" (если есть)
- [ ] Должны показать 2 тура с скидками
- [ ] Париж романтик - скидка 10%
- [ ] Стамбул сказка - скидка 15%

### Проверьте клиентов:
- [ ] Если доступна форма клиентов
- [ ] Должны быть 3 клиента:
  - Иванов Петр
  - Петрова Мария
  - Сидоров Алексей

---

## 📊 ПРОВЕРКА БД НАПРЯМУЮ (ДОПОЛНИТЕЛЬНО):

Откройте SQL Server Management Studio и выполните:

```sql
-- Проверьте количество записей
SELECT 'Users' as [Table], COUNT(*) as [Count] FROM Users
UNION ALL SELECT 'Clients', COUNT(*) FROM Clients
UNION ALL SELECT 'Tours', COUNT(*) FROM Tours
UNION ALL SELECT 'Requests', COUNT(*) FROM Requests
UNION ALL SELECT 'Payments', COUNT(*) FROM Payments
UNION ALL SELECT 'Reviews', COUNT(*) FROM Reviews
UNION ALL SELECT 'Favorites', COUNT(*) FROM Favorites;
```

- [ ] Все результаты совпадают с ожидаемыми

---

## 🐛 ЕСЛИ ЧТО-ТО НЕ РАБОТАЕТ:

### Ошибка: "Cannot open database 'TravelAgency'"
```
1. [ ] Убедитесь, что скрипт выполнился полностью
2. [ ] Проверьте сообщения об ошибках в выводе скрипта
3. [ ] Попробуйте выполнить скрипт еще раз
4. [ ] Убедитесь, что у вас есть права на создание БД
```

### Ошибка: "Cannot connect to server"
```
1. [ ] Проверьте имя сервера в AppConfig.cs
2. [ ] Убедитесь, что SQL Server запущен
3. [ ] Попробуйте другие имена: localhost, (local), YOUR_PC_NAME
4. [ ] Проверьте строку подключения
```

### Ошибка: "Login failed"
```
1. [ ] Проверьте логин/пароль (admin/admin123)
2. [ ] Убедитесь, что пользователи были добавлены
3. [ ] Проверьте, что БД создана
4. [ ] Попробуйте выполнить скрипт еще раз
```

### Ошибка: "Cannot find table 'Users'"
```
1. [ ] Проверьте сообщения выполнения скрипта
2. [ ] Убедитесь, что скрипт выполнился полностью
3. [ ] Попробуйте выполнить скрипт еще раз
4. [ ] Удалите БД и создайте заново
```

---

## 🎯 ФИНАЛЬНАЯ ПРОВЕРКА:

- [ ] БД TravelAgency создана
- [ ] Все 7 таблиц создано
- [ ] Все тестовые данные добавлено
- [ ] Приложение подключается к БД
- [ ] Вход работает правильно
- [ ] Туры загружаются из БД
- [ ] Нет ошибок в консоли

---

## ✅ ГОТОВО!

Если все пункты отмечены - БД полностью готова к работе!

### Дальше:
- Разрабатывайте функционал
- Добавляйте новые туры
- Создавайте заявки
- Добавляйте отзывы

---

## 📞 ПОЛЕЗНЫЕ КОМАНДЫ:

### Пересоздание БД (если нужно очистить):
```sql
-- Удалить БД (ОСТОРОЖНО!)
DROP DATABASE TravelAgency;

-- Потом выполнить Database_Setup.sql еще раз
```

### Очистить все данные (но оставить таблицы):
```sql
TRUNCATE TABLE Favorites;
TRUNCATE TABLE Payments;
TRUNCATE TABLE Reviews;
TRUNCATE TABLE Requests;
DELETE FROM Tours;
DELETE FROM Clients;
DELETE FROM Users;

-- Потом выполнить INSERT части Database_Setup.sql еще раз
```

---

**Дата:**
**Статус:** ✅ Готово к использованию
