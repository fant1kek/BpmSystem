# BpmSystem

Веб-приложение для управления рабочими задачами и заявками (тикет-система / BPM) с клиент-серверной архитектурой и полным развертыванием в Docker.

## Архитектура и структура проекта

Решение (`BpmSystem.slnx`) построено по многослойной архитектуре с разделением на Backend API, SPA-фронтенд и базу данных:

- **`BpmSystem.Api`** — серверная часть на ASP.NET Core Web API:
  - `Controllers/` — обработка HTTP-запросов (`TicketsController`).
  - `Services/` — слой бизнес-логики приложения.
  - `Data/` и `Migrations/` — контекст базы данных и миграции Entity Framework Core.
  - `Models/` — доменные модели сущностей (`Ticket`, `User`).
- **`BpmSystem.Client`** (`BpmSystem.Client.esproj`) — клиентское одностраничное приложение (SPA) на Angular и TypeScript.
- **`docker-compose.yml`** — конфигурация для одновременного запуска базы данных, бэкенда и фронтенда в изолированных контейнерах.

## Технологический стек

- **Backend:** C# / .NET 10 (ASP.NET Core Web API)
- **ORM и база данных:** Entity Framework Core, PostgreSQL 15 (`Npgsql`)
- **Документация API:** OpenAPI (`Microsoft.OpenApi`)
- **Frontend:** Angular, TypeScript
- **Инфраструктура:** Docker, Docker Compose

## Основной функционал

- Создание, просмотр, редактирование и удаление заявок/задач (`Tickets`).
- Привязка заявок к пользователям (`Users`) и отслеживание их статусов.
- Взаимодействие клиентского приложения на Angular с REST API.
- Автоматическое развертывание всех сервисов одной командой через Docker Compose.

## Запуск проекта

### 1. Запуск через Docker Compose (рекомендуемый способ)

Для запуска не требуется локально устанавливать .NET SDK, Node.js или PostgreSQL — достаточно установленного **Docker**.

1. Клонируйте репозиторий и перейдите в папку проекта:

   ```bash
   git clone https://github.com/fant1kek/BpmSystem
   cd BpmSystem
   ```

2. Соберите образы и запустите контейнеры:

   ```bash
   docker-compose up --build
   ```

3. После запуска сервисы будут доступны по следующим адресам:
   - **Веб-интерфейс (Angular):** `http://localhost:4200`
   - **Backend API:** `http://localhost:7147`
   - **PostgreSQL:** `localhost:5432` (БД: `bpm_db`, пользователь: `postgres`)

### 2. Локальный запуск для разработки (без Docker)

1. Запустите экземпляр **PostgreSQL** и проверьте строку подключения в `BpmSystem.Api/appsettings.json`.
2. Примените миграции и запустите серверную часть:
   ```bash
   cd BpmSystem.Api
   dotnet ef database update
   dotnet run
   ```
3. В отдельном терминале установите зависимости и запустите клиентскую часть:
   ```bash
   cd BpmSystem.Client
   npm install
   npm start
   ```
