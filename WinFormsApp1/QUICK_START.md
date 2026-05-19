# 🚀 БЫСТРАЯ СПРАВКА - 3 ШАГА К СТАРТУ

## ⚡ ШАГ 1: Создание БД (5 минут)

### Способ A: SQL Server Management Studio
```
1. Откройте SQL Server Management Studio
2. Откройте файл: WinFormsApp1/Database_Setup.sql
3. Нажмите Execute (F5)
4. Готово! ✅
```

### Способ B: PowerShell
```powershell
sqlcmd -S localhost -i "C:\Users\Д\source\repos\WinFormsApp1\Database_Setup.sql"
```

---

## 🔧 ШАГ 2: Проверка конфигурации (1 минута)

Откройте файл `AppConfig.cs` и проверьте строку подключения:

```csharp
public const string ConnectionString = 
    "Server=.;Database=TravelAgency;Integrated Security=true;TrustServerCertificate=true;";
```

**Если нужно изменить:**
- `Server=.` → имя вашего SQL Server
- Примеры см. в SETUP_INSTRUCTIONS.md

---

## 🎮 ШАГ 3: Запуск приложения (1 минута)

```
1. Откройте WinFormsApp1.sln в Visual Studio
2. Нажмите F5 (Start Debugging)
3. Введите логин и пароль
4. Приложение запущено! ✅
```

### Учетные данные:
```
Администратор:
  Логин: admin
  Пароль: admin123

Обычный пользователь:
  Логин: user1
  Пароль: user123
```

---

## 📝 ОСНОВНЫЕ ОПЕРАЦИИ:

### Просмотр туров
1. Войдите в приложение
2. Форма Form2 отображает все туры
3. Используйте поиск для фильтрации

### Добавление тура
1. Нажмите кнопку "Добавить тур"
2. Заполните форму
3. Нажмите OK

### Удаление тура
1. Выберите тур в таблице
2. Нажмите "Удалить"
3. Подтвердите удаление

### Оформление заявки
1. Выберите тур
2. Нажмите "Заявка"
3. Выберите клиента
4. Подтвердите

### Управление клиентами
1. Нажмите "Клиент"
2. Добавьте нового клиента
3. Используйте в заявках

---

## 🆘 ПРОБЛЕМЫ И РЕШЕНИЯ:

### ❌ "Cannot open database 'TravelAgency'"
✅ **Решение:** Запустите Database_Setup.sql

### ❌ "Cannot connect to server"
✅ **Решение:** Проверьте имя сервера в AppConfig.cs

### ❌ "Login failed"
✅ **Решение:** Проверьте логин/пароль в таблице Users

### ❌ "Приложение не запускается"
✅ **Решение:** Перезапустите Visual Studio и нажмите F5

---

## 📚 ФАЙЛЫ ДОКУМЕНТАЦИИ:

```
README.md                    - Основное описание
SETUP_INSTRUCTIONS.md        - Подробная инструкция
SOLUTION_SUMMARY.md          - Что было исправлено
FINAL_SUMMARY.md             - Итоговая сводка
CHECKLIST.md                 - Чек-лист проверки
SQL_EXAMPLES.txt             - Примеры для форм
Database_Setup.sql           - SQL скрипт БД
QUICK_START.md               - Эта справка
AppConfig.cs                 - Конфигурация
SessionManager.cs            - Сессии пользователя
```

---

## 💡 ПОЛЕЗНЫЕ КОМАНДЫ:

```bash
# Собрать проект
dotnet build

# Очистить проект
dotnet clean

# Запустить в режиме Release
dotnet run -c Release
```

---

## 🎯 ЧЕКЛИСТ ДО ЗАПУСКА:

- [ ] Создана БД TravelAgency
- [ ] Проверена строка подключения в AppConfig.cs
- [ ] Visual Studio переоткрыта
- [ ] Проект собирается без ошибок
- [ ] Приложение запускается (F5)
- [ ] Вход работает (admin/admin123)
- [ ] Видны туры в главной форме

---

## 🚀 УСПЕШНЫЙ СТАРТ! 🎉

Если вы выполнили все 3 шага - приложение готово к работе!

Вопросы? Смотрите:
1. SETUP_INSTRUCTIONS.md - для подробной инструкции
2. SQL_EXAMPLES.txt - для примеров кода
3. SOLUTION_SUMMARY.md - для понимания архитектуры

**Happy coding!** 💻
