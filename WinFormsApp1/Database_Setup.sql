/*
    ========================================
    SQL СКРИПТ СОЗДАНИЯ БД ДЛЯ ТУРАГЕНТСТВА
    ========================================

    Этот скрипт:
    1. Создает БД TravelAgency (если не существует)
    2. Создает все необходимые таблицы
    3. Добавляет тестовые данные
    4. Может выполняться несколько раз без ошибок (IF NOT EXISTS проверки)

    Структура таблиц:
    - Users (Пользователи - админы, менеджеры, пользователи)
    - Clients (Клиенты - туристы)
    - Tours (Туры - доступные путешествия)
    - Requests (Заявки - запросы на туры)
    - Payments (Платежи - оплаты за заявки)
    - Reviews (Отзывы - отзывы о турах)
    - Favorites (Избранное - любимые туры пользователей)
*/

USE master;
GO

-- ========================================
-- 1. СОЗДАНИЕ БАЗЫ ДАННЫХ
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TravelAgency')
BEGIN
    CREATE DATABASE TravelAgency;
    PRINT '✅ База данных TravelAgency создана';
END
ELSE
BEGIN
    PRINT '⚠️ База данных TravelAgency уже существует';
END
GO

USE TravelAgency;
GO

-- ========================================
-- 2. СОЗДАНИЕ ТАБЛИЦ
-- ========================================

-- Таблица: Пользователи системы
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) UNIQUE NOT NULL,
        Password NVARCHAR(255) NOT NULL,
        Email NVARCHAR(100),
        FirstName NVARCHAR(50),
        LastName NVARCHAR(50),
        Phone NVARCHAR(20),
        Role NVARCHAR(20) DEFAULT 'User', -- 'Admin', 'Manager', 'User'
        IsActive BIT DEFAULT 1,
        LastLoginDate DATETIME,
        CreatedAt DATETIME DEFAULT GETDATE(),

        CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'Manager', 'User'))
    );
    PRINT '✅ Таблица Users создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Users уже существует';
END
GO

-- Таблица: Клиенты (туристы)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clients')
BEGIN
    CREATE TABLE Clients (
        ClientID INT PRIMARY KEY IDENTITY(1,1),
        LastName NVARCHAR(50) NOT NULL,
        FirstName NVARCHAR(50) NOT NULL,
        Patronymic NVARCHAR(50),
        BirthDate DATE,
        Passport NVARCHAR(20) UNIQUE,
        Phone NVARCHAR(20) NOT NULL,
        Email NVARCHAR(100),
        Address NVARCHAR(500),
        RegistrationDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
    PRINT '✅ Таблица Clients создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Clients уже существует';
END
GO

-- Таблица: Туры
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tours')
BEGIN
    CREATE TABLE Tours (
        TourID INT PRIMARY KEY IDENTITY(1,1),
        TourName NVARCHAR(200) NOT NULL,
        Country NVARCHAR(100),
        City NVARCHAR(100),
        Duration INT,
        Price DECIMAL(10,2),
        Description NVARCHAR(1000),
        IsHot BIT DEFAULT 0,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        AvailablePlaces INT DEFAULT 10,
        CreatedAt DATETIME DEFAULT GETDATE(),
        UpdatedAt DATETIME DEFAULT GETDATE(),

        CONSTRAINT CK_Tours_Price CHECK (Price >= 0),
        CONSTRAINT CK_Tours_Duration CHECK (Duration > 0),
        CONSTRAINT CK_Tours_Discount CHECK (DiscountPercent >= 0 AND DiscountPercent <= 100)
    );
    PRINT '✅ Таблица Tours создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Tours уже существует';
END
GO

-- Таблица: Заявки на туры
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Requests')
BEGIN
    CREATE TABLE Requests (
        RequestID INT PRIMARY KEY IDENTITY(1,1),
        RequestDate DATETIME DEFAULT GETDATE(),
        ClientID INT NOT NULL,
        TourID INT NOT NULL,
        EmployeeID INT,
        Status NVARCHAR(20) DEFAULT 'Оформляется',
        TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
        Notes NVARCHAR(500),

        CONSTRAINT FK_Requests_Clients FOREIGN KEY (ClientID) REFERENCES Clients(ClientID),
        CONSTRAINT FK_Requests_Tours FOREIGN KEY (TourID) REFERENCES Tours(TourID),
        CONSTRAINT FK_Requests_Users FOREIGN KEY (EmployeeID) REFERENCES Users(UserID),
        CONSTRAINT CK_Requests_Status CHECK (Status IN ('Оформляется', 'Подтверждена', 'Отменена', 'Завершена'))
    );
    CREATE INDEX IX_Requests_ClientID ON Requests(ClientID);
    CREATE INDEX IX_Requests_TourID ON Requests(TourID);
    CREATE INDEX IX_Requests_Status ON Requests(Status);
    PRINT '✅ Таблица Requests создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Requests уже существует';
END
GO

-- Ensure RequestDate has a default constraint (GETDATE()) if not present
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Requests')
BEGIN
    -- Ensure RequestDate has a default constraint (GETDATE()) and is NOT NULL
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Requests')
    BEGIN
        -- Fill existing NULL RequestDate values with current date
        UPDATE Requests SET RequestDate = GETDATE() WHERE RequestDate IS NULL;

        -- Alter column to be NOT NULL
        BEGIN TRY
            ALTER TABLE Requests ALTER COLUMN RequestDate DATETIME NOT NULL;
            PRINT '✅ Установлен NOT NULL для Requests.RequestDate';
        END TRY
        BEGIN CATCH
            PRINT '⚠️ Не удалось изменить RequestDate на NOT NULL или уже установлено';
        END CATCH

        IF NOT EXISTS (
            SELECT dc.name FROM sys.default_constraints dc
            JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
            WHERE OBJECT_NAME(dc.parent_object_id) = 'Requests' AND c.name = 'RequestDate'
        )
        BEGIN
            ALTER TABLE Requests ADD CONSTRAINT DF_Requests_RequestDate DEFAULT GETDATE() FOR RequestDate;
            PRINT '✅ Добавлен DEFAULT GETDATE() для Requests.RequestDate';
        END
        ELSE
        BEGIN
            PRINT 'ℹ️ DEFAULT для Requests.RequestDate уже существует';
        END
    END
END
GO

-- Таблица: Платежи
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Payments')
BEGIN
    CREATE TABLE Payments (
        PaymentID INT PRIMARY KEY IDENTITY(1,1),
        PayDate DATETIME DEFAULT GETDATE(),
        Amount DECIMAL(10,2) NOT NULL,
        Method NVARCHAR(20),
        RequestID INT NOT NULL,
        Notes NVARCHAR(500),

        CONSTRAINT FK_Payments_Requests FOREIGN KEY (RequestID) REFERENCES Requests(RequestID),
        CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
        CONSTRAINT CK_Payments_Method CHECK (Method IN ('Наличные', 'Карта', 'Перевод', 'Чек'))
    );
    CREATE INDEX IX_Payments_RequestID ON Payments(RequestID);
    PRINT '✅ Таблица Payments создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Payments уже существует';
END
GO

-- Таблица: Отзывы о турах
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reviews')
BEGIN
    CREATE TABLE Reviews (
        ReviewID INT PRIMARY KEY IDENTITY(1,1),
        ClientID INT NOT NULL,
        TourID INT NOT NULL,
        Rating INT NOT NULL,
        Comment NVARCHAR(1000),
        ReviewDate DATETIME DEFAULT GETDATE(),

        CONSTRAINT FK_Reviews_Clients FOREIGN KEY (ClientID) REFERENCES Clients(ClientID),
        CONSTRAINT FK_Reviews_Tours FOREIGN KEY (TourID) REFERENCES Tours(TourID),
        CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
    );
    CREATE INDEX IX_Reviews_TourID ON Reviews(TourID);
    PRINT '✅ Таблица Reviews создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Reviews уже существует';
END
GO

-- Таблица: Избранные туры
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Favorites')
BEGIN
    CREATE TABLE Favorites (
        FavoriteID INT PRIMARY KEY IDENTITY(1,1),
        UserID INT NOT NULL,
        TourID INT NOT NULL,
        AddedDate DATETIME DEFAULT GETDATE(),

        CONSTRAINT FK_Favorites_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
        CONSTRAINT FK_Favorites_Tours FOREIGN KEY (TourID) REFERENCES Tours(TourID),
        CONSTRAINT UQ_Favorites_UserTour UNIQUE (UserID, TourID)
    );
    CREATE INDEX IX_Favorites_UserID ON Favorites(UserID);
    PRINT '✅ Таблица Favorites создана';
END
ELSE
BEGIN
    PRINT '⚠️ Таблица Favorites уже существует';
END
GO

-- ========================================
-- 3. ДОБАВЛЕНИЕ ТЕСТОВЫХ ДАННЫХ
-- ========================================
PRINT '';
PRINT '════════════════════════════════════';
PRINT 'ДОБАВЛЕНИЕ ТЕСТОВЫХ ДАННЫХ';
PRINT '════════════════════════════════════';

-- Пользователи
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Password, Email, FirstName, LastName, Phone, Role, IsActive)
    VALUES 
        ('admin', 'admin123', 'admin@travel.ru', 'Администратор', 'Системный', '+79991111111', 'Admin', 1),
        ('manager', 'manager123', 'manager@travel.ru', 'Менеджер', 'Иванов', '+79992222222', 'Manager', 1),
        ('user', 'user123', 'user@travel.ru', 'Клиент', 'Петров', '+79993333333', 'User', 1);
    PRINT '✅ Пользователи добавлены (admin, manager, user)';
END
ELSE
BEGIN
    PRINT '⚠️ Пользователи уже существуют';
END
GO

-- Туры
IF NOT EXISTS (SELECT * FROM Tours WHERE TourName = 'Римские каникулы')
BEGIN
    INSERT INTO Tours (TourName, Country, City, Duration, Price, Description, IsHot, DiscountPercent, AvailablePlaces)
    VALUES 
        ('Римские каникулы', 'Италия', 'Рим', 7, 95000.00, 'Классический тур по Древнему Риму с посещением Колизея, Форума и Ватикана', 0, 0, 15),
        ('Париж романтик', 'Франция', 'Париж', 5, 87000.00, 'Романтичный выходной в столице Франции: Эйфелева башня, Лувр, прогулки по Сене', 1, 10, 12),
        ('Стамбул сказка', 'Турция', 'Стамбул', 6, 65000.00, 'Экзотический тур по Турции: Голубая мечеть, мечеть Сулеймана, базары и пролив Босфор', 1, 15, 20);
    PRINT '✅ Туры добавлены (3 тура)';
END
ELSE
BEGIN
    PRINT '⚠️ Туры уже существуют';
END
GO

-- Клиенты
IF NOT EXISTS (SELECT * FROM Clients WHERE LastName = 'Иванов')
BEGIN
    INSERT INTO Clients (LastName, FirstName, Patronymic, BirthDate, Passport, Phone, Email, Address, IsActive)
    VALUES 
        ('Иванов', 'Петр', 'Сергеевич', '1990-05-15', '1234 567890', '+79991234567', 'ivanov@mail.ru', 'Москва, ул. Тверская 1', 1),
        ('Петрова', 'Мария', 'Ивановна', '1992-08-22', '9876 543210', '+79992345678', 'petrova@mail.ru', 'Санкт-Петербург, пр. Невский 25', 1),
        ('Сидоров', 'Алексей', 'Викторович', '1988-03-10', '5555 666777', '+79993456789', 'sidorov@mail.ru', 'Казань, ул. Красная 50', 1);
    PRINT '✅ Клиенты добавлены (3 клиента)';
END
ELSE
BEGIN
    PRINT '⚠️ Клиенты уже существуют';
END
GO

-- Заявки
IF NOT EXISTS (SELECT * FROM Requests WHERE RequestID = 1)
BEGIN
    DECLARE @ClientID_1 INT = (SELECT ClientID FROM Clients WHERE LastName = 'Иванов');
    DECLARE @ClientID_2 INT = (SELECT ClientID FROM Clients WHERE LastName = 'Петрова');
    DECLARE @ClientID_3 INT = (SELECT ClientID FROM Clients WHERE LastName = 'Сидоров');
    DECLARE @TourID_1 INT = (SELECT TourID FROM Tours WHERE TourName = 'Римские каникулы');
    DECLARE @TourID_2 INT = (SELECT TourID FROM Tours WHERE TourName = 'Париж романтик');
    DECLARE @TourID_3 INT = (SELECT TourID FROM Tours WHERE TourName = 'Стамбул сказка');
    DECLARE @EmployeeID INT = (SELECT UserID FROM Users WHERE Username = 'manager');

    INSERT INTO Requests (ClientID, TourID, EmployeeID, Status, TotalAmount, Notes)
    VALUES 
        (@ClientID_1, @TourID_1, @EmployeeID, 'Подтверждена', 95000.00, 'На 2 человека'),
        (@ClientID_2, @TourID_2, @EmployeeID, 'Оформляется', 87000.00, 'Премиум номер отеля'),
        (@ClientID_3, @TourID_3, @EmployeeID, 'Завершена', 55250.00, 'Со скидкой 15%');
    PRINT '✅ Заявки добавлены (3 заявки с разными статусами)';
END
ELSE
BEGIN
    PRINT '⚠️ Заявки уже существуют';
END
GO

-- Платежи
IF NOT EXISTS (SELECT * FROM Payments WHERE PaymentID = 1)
BEGIN
    DECLARE @RequestID_1 INT = (SELECT TOP 1 RequestID FROM Requests ORDER BY RequestID);
    DECLARE @RequestID_2 INT = (SELECT TOP 1 RequestID FROM Requests ORDER BY RequestID DESC);

    INSERT INTO Payments (Amount, Method, RequestID, Notes)
    VALUES 
        (95000.00, 'Карта', @RequestID_1, 'Полная оплата'),
        (43500.00, 'Перевод', @RequestID_2, 'Первый взнос 50%');
    PRINT '✅ Платежи добавлены (2 платежа)';
END
ELSE
BEGIN
    PRINT '⚠️ Платежи уже существуют';
END
GO

-- Отзывы
IF NOT EXISTS (SELECT * FROM Reviews WHERE ReviewID = 1)
BEGIN
    DECLARE @ClientID INT = (SELECT TOP 1 ClientID FROM Clients);
    DECLARE @TourID INT = (SELECT TOP 1 TourID FROM Tours WHERE TourName = 'Римские каникулы');

    INSERT INTO Reviews (ClientID, TourID, Rating, Comment)
    VALUES 
        (@ClientID, @TourID, 5, 'Отличный тур! Все очень понравилось. Рекомендую всем!');
    PRINT '✅ Отзывы добавлены (1 отзыв)';
END
ELSE
BEGIN
    PRINT '⚠️ Отзывы уже существуют';
END
GO

-- Избранные туры
IF NOT EXISTS (SELECT * FROM Favorites WHERE FavoriteID = 1)
BEGIN
    DECLARE @UserID INT = (SELECT TOP 1 UserID FROM Users WHERE Role = 'User');
    DECLARE @TourID_Paris INT = (SELECT TourID FROM Tours WHERE TourName = 'Париж романтик');

    IF @UserID IS NOT NULL AND @TourID_Paris IS NOT NULL
    BEGIN
        INSERT INTO Favorites (UserID, TourID)
        VALUES (@UserID, @TourID_Paris);
        PRINT '✅ Избранные туры добавлены';
    END
END
ELSE
BEGIN
    PRINT '⚠️ Избранные туры уже существуют';
END
GO

-- ========================================
-- 4. ИНФОРМАЦИОННЫЕ ЗАПРОСЫ
-- ========================================
PRINT '';
PRINT '════════════════════════════════════';
PRINT 'ИНФОРМАЦИЯ О БАЗЕ ДАННЫХ';
PRINT '════════════════════════════════════';

SELECT 'Пользователи:' AS Раздел, COUNT(*) AS Количество FROM Users
UNION ALL
SELECT 'Клиенты:', COUNT(*) FROM Clients
UNION ALL
SELECT 'Туры:', COUNT(*) FROM Tours
UNION ALL
SELECT 'Заявки:', COUNT(*) FROM Requests
UNION ALL
SELECT 'Платежи:', COUNT(*) FROM Payments
UNION ALL
SELECT 'Отзывы:', COUNT(*) FROM Reviews
UNION ALL
SELECT 'Избранные туры:', COUNT(*) FROM Favorites;

PRINT '';
PRINT '════════════════════════════════════';
PRINT '✅ СКРИПТ УСПЕШНО ЗАВЕРШЕН!';
PRINT '════════════════════════════════════';
PRINT '';
PRINT 'Тестовые учетные данные:';
PRINT '  • Администратор: admin / admin123';
PRINT '  • Менеджер: manager / manager123';
PRINT '  • Пользователь: user / user123';
PRINT '';
PRINT 'Добавлено:';
PRINT '  • 3 пользователя';
PRINT '  • 3 клиента';
PRINT '  • 3 тура (2 горящих)';
PRINT '  • 3 заявки';
PRINT '  • 2 платежа';
PRINT '  • 1 отзыв';
PRINT '';
