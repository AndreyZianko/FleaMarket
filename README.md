# 🛒 FleaMarket (Барахолка)

Онлайн-барахолка — площадка для размещения и поиска объявлений о продаже вещей.

## Архитектура

```
FleaMarket/
├── src/
│   ├── FleaMarket.Core/           # Доменные модели и интерфейсы
│   ├── FleaMarket.Infrastructure/  # EF Core, репозитории, MSSQL
│   ├── FleaMarket.Api/            # ASP.NET Core Web API (REST)
│   ├── FleaMarket.McpServer/      # MCP сервер (stdio)
│   └── fleamarket-web/            # React + TypeScript (Vite)
├── docker-compose.yml             # MSSQL Server в Docker
└── FleaMarket.sln
```

## Стек технологий

- **Backend:** .NET 9, ASP.NET Core, Entity Framework Core
- **Database:** Microsoft SQL Server
- **Frontend:** React 18 + TypeScript + Vite
- **Auth:** JWT Bearer tokens
- **MCP Server:** Model Context Protocol (stdio) — подключение к GitHub, БД, API

## Быстрый старт

### 1. Запустить MSSQL

```bash
docker compose up -d
```

### 2. Запустить API

```bash
cd src/FleaMarket.Api
dotnet run
```

API будет доступен на `http://localhost:5139`.
БД создастся автоматически при первом запуске (auto-migration в dev-режиме).

### 3. Запустить фронтенд

```bash
cd src/fleamarket-web
npm install
npm run dev
```

Фронтенд будет на `http://localhost:5173`.

## MCP Server

MCP сервер предоставляет инструменты для AI-ассистентов:

### Доступные инструменты

| Инструмент | Описание |
|---|---|
| `ConfigureDatabase` | Подключение к MSSQL базе данных |
| `GetDatabaseSchema` | Получить схему БД |
| `QueryDatabase` | Выполнить read-only SQL запрос |
| `GetTableStats` | Статистика по таблицам |
| `ConfigureGitHub` | Подключение к GitHub репозиторию |
| `GetRepoInfo` | Информация о репозитории |
| `ListIssues` | Список issues |
| `CreateIssue` | Создать issue |
| `ListPullRequests` | Список PR |
| `GetFileContent` | Содержимое файла из GitHub |
| `SearchListings` | Поиск объявлений через API |
| `GetListing` | Детали объявления |
| `GetCategories` | Список категорий |

### Подключение MCP к VS Code

В `.vscode/mcp.json` уже настроена конфигурация:

```json
{
  "mcpServers": {
    "fleamarket": {
      "command": "dotnet",
      "args": ["run", "--project", "src/FleaMarket.McpServer/FleaMarket.McpServer.csproj"]
    }
  }
}
```

### Подключение MCP к Claude Desktop

Добавьте в `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "fleamarket": {
      "command": "dotnet",
      "args": ["run", "--project", "C:/FleaMarket/src/FleaMarket.McpServer/FleaMarket.McpServer.csproj"]
    }
  }
}
```

## API Endpoints

| Метод | URL | Описание |
|---|---|---|
| POST | `/api/auth/register` | Регистрация |
| POST | `/api/auth/login` | Вход |
| GET | `/api/listings` | Список объявлений |
| GET | `/api/listings/search` | Поиск |
| GET | `/api/listings/{id}` | Детали объявления |
| POST | `/api/listings` | Создать объявление (auth) |
| PUT | `/api/listings/{id}` | Обновить (auth, owner) |
| DELETE | `/api/listings/{id}` | Удалить (auth, owner) |
| GET | `/api/categories` | Категории |
| GET | `/api/messages` | Мои сообщения (auth) |
| POST | `/api/messages` | Отправить сообщение (auth) |
