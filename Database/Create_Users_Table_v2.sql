-- Создание таблицы Users (сотрудники)
CREATE TABLE Users (
	UserID INT PRIMARY KEY IDENTITY(1,1),
	Username NVARCHAR(50) NOT NULL UNIQUE,
	Password NVARCHAR(255) NOT NULL,
	FullName NVARCHAR(100) NOT NULL,
	Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Manager', 'User')),
	Email NVARCHAR(100),
	Phone NVARCHAR(20),
	IsActive BIT NOT NULL DEFAULT 1,
	CreatedDate DATETIME DEFAULT GETDATE()
);

-- Тестовые пользователи (в демонстрационных целях пароли записаны в явном виде)
-- В production храните только безопасные хеши паролей (bcrypt/argon2 и т.п.)
INSERT INTO Users (Username, Password, FullName, Role, Email, Phone)
VALUES 
('admin', 'admin123', 'Администратор Системы', 'Admin', 'admin@travel.ru', '+79990000001'),
('manager', 'manager123', 'Менеджер Турагентства', 'Manager', 'manager@travel.ru', '+79990000002'),
('client', 'client123', 'Тестовый Клиент', 'User', 'client@travel.ru', '+79990000003');
