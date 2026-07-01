# 🎮 GameConsoleCatalog

Учебный REST API на **ASP.NET Core 8** для ведения каталога игровых консолей с хранением данных в **SQL Server** через **Entity Framework Core**.

## Возможности

- Получение списка всех консолей (краткая информация)
- Получение полной информации о консоли по id
- Добавление новой консоли с валидацией данных
- Удаление консоли по id
- Хранение данных в SQL Server (EF Core Code First + миграции)
- In-memory заглушка репозитория для тестов/разработки без БД

## Стек технологий

| Компонент       | Технология                          |
|-----------------|--------------------------------------|
| Платформа       | .NET 8 / ASP.NET Core Web API       |
| Доступ к данным | Entity Framework Core 8 (SQL Server) |
| Формат обмена   | JSON                                  |

## Структура проекта

```
GameConsoleCatalog/
├── Api/                    # контроллеры и модели ответов API
│   ├── GameConsoleController.cs
│   ├── RootController.cs
│   └── ApiMessages.cs
├── Model/                  # доменная модель и бизнес-логика
│   ├── GameConsole.cs
│   ├── GameConsoleHeader.cs
│   ├── GameConsoleProperties.cs
│   ├── Brand.cs
│   ├── ConsoleType.cs
│   ├── GameConsoleScenarios.cs     # сценарии use-case'ов
│   ├── IGameConsoleRepository.cs   # интерфейс хранилища
│   └── Exceptions.cs
├── Rdb/                     # реализация хранилища на EF Core / SQL Server
│   ├── ApplicationDbContext.cs
│   ├── DbGameConsole.cs
│   ├── GameConsoleStorage.cs
│   └── Migrations/
├── Stub/                    # in-memory заглушка репозитория
│   └── GameConsoleRepositoryStub.cs
├── Program.cs
└── appsettings.json
```

Архитектура следует принципу разделения слоёв: **Api** (контроллеры) → **Model** (доменная логика и интерфейс репозитория) → **Rdb/Stub** (реализация хранилища), что позволяет легко подменять источник данных через DI.

## Требования

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express или полная версия)

## Быстрый старт

1. Клонируйте репозиторий:

   ```bash
   git clone <repository-url>
   cd GameConsoleCatalogWithDB
   ```

2. Настройте строку подключения к БД в `GameConsoleCatalog/appsettings.json`:

   ```json
   "ConnectionStrings": {
     "LocalDbConnection": "Data Source=.\\SQLEXPRESS; Initial Catalog=game_console_db; Integrated Security=SSPI; TrustServerCertificate=True;"
   }
   ```

3. Примените миграции для создания базы данных:

   ```bash
   cd GameConsoleCatalog
   dotnet ef database update
   ```

4. Запустите приложение:

   ```bash
   dotnet run
   ```

Сервер по умолчанию поднимается на `http://localhost:8080`.

## API

| Метод  | Маршрут                  | Описание                              |
|--------|--------------------------|----------------------------------------|
| GET    | `/api`                   | Проверка, что сервер запущен          |
| GET    | `/api/ping`              | Health-check (`pong`)                  |
| GET    | `/api/game-console`      | Список всех консолей (краткая инфо)   |
| GET    | `/api/game-console/{id}` | Полная информация о консоли по id     |
| POST   | `/api/game-console`      | Добавление новой консоли               |
| DELETE | `/api/game-console/{id}` | Удаление консоли по id                 |

### Пример запроса — добавление консоли

```http
POST /api/game-console
Content-Type: application/json

{
  "header": {
    "title": "PlayStation 5",
    "producerCountryName": "China",
    "price": 30000,
    "releaseYear": 2020
  },
  "brand": {
    "name": "PlayStation",
    "webSiteUrl": "https://www.playstation.com"
  },
  "properties": {
    "ram": 16384,
    "consoleType": 2,
    "diskSize": 825,
    "weight": 4500
  }
}
```

Успешный ответ — `200 OK` с заголовком созданной консоли (`GameConsoleHeader`, включая присвоенный `id`).

### Коды ошибок

| Код | Ситуация                          |
|-----|-------------------------------------|
| 400 | Невалидные данные консоли при добавлении |
| 404 | Консоль с указанным id не найдена   |

## Модель данных

- **GameConsole** — полная информация: `Header`, `Brand`, `Properties`
- **GameConsoleHeader** — id, название, страна-производитель, цена, год релиза
- **Brand** — производитель: название, сайт
- **GameConsoleProperties** — характеристики: RAM, тип консоли (`Portable` / `Stationary`), объём памяти, вес

## Заметки

Проект создан в учебных целях в рамках курса по C# / ASP.NET Core.
