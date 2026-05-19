# 📊 СТРУКТУРА БАЗЫ ДАННЫХ - ТУРАГЕНТСТВО

## 📋 Таблицы и связи

### 1. 👤 **Users** (Пользователи системы)
Хранит информацию о пользователях приложения (администраторы, менеджеры, клиенты).

| Поле | Тип | Описание |
|------|-----|---------|
| `UserID` | INT | Уникальный идентификатор (Primary Key, Auto-increment) |
| `Username` | NVARCHAR(50) | Логин (уникальный) |
| `Password` | NVARCHAR(255) | Пароль |
| `Email` | NVARCHAR(100) | Email адрес |
| `FirstName` | NVARCHAR(50) | Имя |
| `LastName` | NVARCHAR(50) | Фамилия |
| `Phone` | NVARCHAR(20) | Телефон |
| `Role` | NVARCHAR(20) | Роль: Admin, Manager, User |
| `IsActive` | BIT | Активен ли пользователь (1 = да, 0 = нет) |
| `LastLoginDate` | DATETIME | Дата последнего входа |
| `CreatedAt` | DATETIME | Дата создания учетной записи |

**Тестовые данные:**
```
admin    / admin123    (Admin)
manager  / manager123  (Manager)
user     / user123     (User)
```

---

### 2. 👥 **Clients** (Клиенты - туристы)
Хранит информацию о клиентах (туристах), которые бронируют туры.

| Поле | Тип | Описание |
|------|-----|---------|
| `ClientID` | INT | Уникальный идентификатор (Primary Key) |
| `LastName` | NVARCHAR(50) | Фамилия (обязательно) |
| `FirstName` | NVARCHAR(50) | Имя (обязательно) |
| `Patronymic` | NVARCHAR(50) | Отчество |
| `BirthDate` | DATE | Дата рождения |
| `Passport` | NVARCHAR(20) | Номер паспорта (уникальный) |
| `Phone` | NVARCHAR(20) | Телефон (обязательно) |
| `Email` | NVARCHAR(100) | Email адрес |
| `Address` | NVARCHAR(500) | Адрес проживания |
| `RegistrationDate` | DATETIME | Дата регистрации |
| `IsActive` | BIT | Активен ли клиент (1 = да, 0 = нет) |

**Тестовые данные:**
- Иванов Петр Сергеевич (паспорт: 1234 567890)
- Петрова Мария Ивановна (паспорт: 9876 543210)
- Сидоров Алексей Викторович (паспорт: 5555 666777)

---

### 3. 🏝️ **Tours** (Туры)
Хранит информацию о доступных турах и путешествиях.

| Поле | Тип | Описание |
|------|-----|---------|
| `TourID` | INT | Уникальный идентификатор (Primary Key) |
| `TourName` | NVARCHAR(200) | Название тура |
| `Country` | NVARCHAR(100) | Страна назначения |
| `City` | NVARCHAR(100) | Город |
| `Duration` | INT | Продолжительность в днях |
| `Price` | DECIMAL(10,2) | Цена в рублях |
| `Description` | NVARCHAR(1000) | Описание тура |
| `IsHot` | BIT | Горящий ли тур (1 = горячий, 0 = обычный) |
| `DiscountPercent` | DECIMAL(5,2) | Скидка в процентах |
| `AvailablePlaces` | INT | Количество доступных мест |
| `CreatedAt` | DATETIME | Дата добавления |
| `UpdatedAt` | DATETIME | Дата последнего обновления |

**Тестовые данные:**
```
1. Римские каникулы (Италия, Рим)
   - 7 дней, 95000 руб, 15 мест
   
2. Париж романтик (Франция, Париж) - ГОРЯЩИЙ!
   - 5 дней, 87000 руб, скидка 10%, 12 мест
   
3. Стамбул сказка (Турция, Стамбул) - ГОРЯЩИЙ!
   - 6 дней, 65000 руб, скидка 15%, 20 мест
```

---

### 4. 📝 **Requests** (Заявки на туры)
Хранит информацию о заявках клиентов на туры.

| Поле | Тип | Описание |
|------|-----|---------|
| `RequestID` | INT | Уникальный идентификатор (Primary Key) |
| `RequestDate` | DATETIME | Дата создания заявки |
| `ClientID` | INT | FK на Clients - клиент |
| `TourID` | INT | FK на Tours - тур |
| `EmployeeID` | INT | FK на Users - менеджер (сотрудник) |
| `Status` | NVARCHAR(20) | Статус: Оформляется, Подтверждена, Отменена, Завершена |
| `TotalPrice` | DECIMAL(10,2) | Итоговая стоимость |
| `Notes` | NVARCHAR(500) | Примечания (спец. требования, комнаты и т.д.) |

**Индексы:**
- `ClientID` - для быстрого поиска заявок клиента
- `TourID` - для поиска заявок по турам
- `Status` - для фильтрации по статусу

**Тестовые данные:**
```
1. Иванов → Римские каникулы (Подтверждена, 95000 руб)
2. Петрова → Париж романтик (Оформляется, 87000 руб)
3. Сидоров → Стамбул сказка (Завершена, 55250 руб со скидкой)
```

---

### 5. 💳 **Payments** (Платежи)
Хранит информацию о платежах по заявкам.

| Поле | Тип | Описание |
|------|-----|---------|
| `PaymentID` | INT | Уникальный идентификатор (Primary Key) |
| `PayDate` | DATETIME | Дата платежа |
| `Amount` | DECIMAL(10,2) | Сумма платежа (обязательно) |
| `Method` | NVARCHAR(20) | Способ оплаты: Наличные, Карта, Перевод, Чек |
| `RequestID` | INT | FK на Requests - заявка |
| `Notes` | NVARCHAR(500) | Примечания |

**Индексы:**
- `RequestID` - для поиска платежей по заявке

**Тестовые данные:**
```
1. Платеж 95000 руб (Карта) - полная оплата
2. Платеж 43500 руб (Перевод) - первый взнос 50%
```

---

### 6. ⭐ **Reviews** (Отзывы о турах)
Хранит отзывы клиентов о турах.

| Поле | Тип | Описание |
|------|-----|---------|
| `ReviewID` | INT | Уникальный идентификатор (Primary Key) |
| `ClientID` | INT | FK на Clients - автор отзыва |
| `TourID` | INT | FK на Tours - тур, о котором отзыв |
| `Rating` | INT | Рейтинг от 1 до 5 (обязательно) |
| `Comment` | NVARCHAR(1000) | Текст отзыва |
| `ReviewDate` | DATETIME | Дата отзыва |

**Индексы:**
- `TourID` - для получения всех отзывов о туре

**Тестовые данные:**
```
Отзыв о "Римских каникулах" (5 звезд)
"Отличный тур! Все очень понравилось. Рекомендую всем!"
```

---

### 7. ❤️ **Favorites** (Избранные туры)
Хранит информацию об избранных турах пользователей.

| Поле | Тип | Описание |
|------|-----|---------|
| `FavoriteID` | INT | Уникальный идентификатор (Primary Key) |
| `UserID` | INT | FK на Users - пользователь |
| `TourID` | INT | FK на Tours - избранный тур |
| `AddedDate` | DATETIME | Дата добавления |

**Ограничения:**
- Уникальная пара (UserID, TourID) - один тур не может быть добавлен в избранное дважды

**Индексы:**
- `UserID` - для быстрого получения избранных туров пользователя

---

## 🔗 Диаграмма связей

```
┌─────────────────────────────────────────────────────────────┐
│                                                             │
│  Users                    Clients                  Tours    │
│  ├─ UserID (PK)          ├─ ClientID (PK)         ├─ TourID │
│  ├─ Username             ├─ LastName              ├─ Name   │
│  ├─ Role                 ├─ FirstName             ├─ Price  │
│  └─ ...                  └─ ...                   └─ ...    │
│     │                       │                       │       │
│     │                       │                       │       │
│     └────────┬──────────────┼───────────┬──────────┘       │
│              │              │           │                 │
│          Requests ←─────────┘           │                 │
│          ├─ RequestID (PK)              │                 │
│          ├─ ClientID (FK)               │                 │
│          ├─ TourID (FK) ────────────────┘                 │
│          ├─ EmployeeID (FK)──────┐                       │
│          └─ Status               │                       │
│             │                    │                       │
│             │                    └──────┐                │
│             │                           │                │
│          Payments              Favorites               │
│          ├─ PaymentID (PK)     ├─ FavoriteID (PK)       │
│          ├─ RequestID (FK) ────┘ ├─ UserID (FK) ────────┘
│          └─ ...                  └─ TourID (FK) ────────┐
│                                                         │
│          Reviews                                        │
│          ├─ ReviewID (PK)                               │
│          ├─ ClientID (FK) ──┬────────────────────────┬─┘
│          ├─ TourID (FK) ────┘                        │
│          └─ Rating                                   │
│                                                      │
└──────────────────────────────────────────────────────┘
```

---

## 🔒 Ограничения и проверки

### Checks (Проверка значений):
```sql
-- Users
CHECK (Role IN ('Admin', 'Manager', 'User'))

-- Tours
CHECK (Price >= 0)
CHECK (Duration > 0)
CHECK (DiscountPercent >= 0 AND DiscountPercent <= 100)

-- Requests
CHECK (Status IN ('Оформляется', 'Подтверждена', 'Отменена', 'Завершена'))

-- Payments
CHECK (Amount > 0)
CHECK (Method IN ('Наличные', 'Карта', 'Перевод', 'Чек'))

-- Reviews
CHECK (Rating BETWEEN 1 AND 5)
```

### Unique (Уникальность):
```sql
-- Users: Username
-- Clients: Passport
-- Favorites: (UserID, TourID) - одна пара на юзера
```

---

## 📈 Примеры часто используемых запросов

### 1. Получить все туры клиента:
```sql
SELECT t.* FROM Tours t
JOIN Requests r ON t.TourID = r.TourID
WHERE r.ClientID = @ClientID;
```

### 2. Получить все заявки менеджера:
```sql
SELECT r.*, c.FirstName, c.LastName, t.TourName
FROM Requests r
JOIN Clients c ON r.ClientID = c.ClientID
JOIN Tours t ON r.TourID = t.TourID
WHERE r.EmployeeID = @EmployeeID
ORDER BY r.RequestDate DESC;
```

### 3. Получить горящие туры:
```sql
SELECT * FROM Tours
WHERE IsHot = 1 AND AvailablePlaces > 0
ORDER BY Price DESC;
```

### 4. Получить статистику по заявкам:
```sql
SELECT Status, COUNT(*) as Count, SUM(TotalPrice) as TotalSum
FROM Requests
GROUP BY Status;
```

### 5. Получить избранные туры пользователя:
```sql
SELECT t.* FROM Tours t
JOIN Favorites f ON t.TourID = f.TourID
WHERE f.UserID = @UserID;
```

---

## 📊 Статистика и отчеты

### Количество записей по таблицам:
```
Пользователи:     3
Клиенты:          3
Туры:             3
Заявки:           3
Платежи:          2
Отзывы:           1
Избранные туры:   1
```

---

## 🚀 Запуск скрипта

```powershell
# Способ 1: Через SQL Server Management Studio
# Откройте Database_Setup.sql и нажмите Execute

# Способ 2: Через cmd/PowerShell
sqlcmd -S localhost -i Database_Setup.sql

# Способ 3: Через sqlcmd с аутентификацией
sqlcmd -S "SERVER_NAME" -U "username" -P "password" -i Database_Setup.sql
```

---

## ✅ Скрипт безопасен для повторного запуска

Все таблицы создаются с проверкой `IF NOT EXISTS`, поэтому скрипт можно запускать несколько раз без ошибок. Тестовые данные также проверяются перед добавлением.
