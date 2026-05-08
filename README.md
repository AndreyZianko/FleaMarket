# 🏷️ FleaMarket

A full-stack Flea Market web application built with **.NET Core 9** (Web API + EF Core) and **React** (TypeScript + Vite + Tailwind CSS).

## Features

- 📋 Browse all active listings with category filters and keyword search
- 🔍 View listing details with seller contact info
- ➕ Post new listings with form validation
- 🗑️ Delete listings
- 💾 SQLite database with EF Core migrations and seed data
- 🎨 Responsive UI built with Tailwind CSS

## Project Structure

```
FleaMarket/
├── FleaMarket.sln                # .NET Solution
├── FleaMarket.API/               # ASP.NET Core 9 Web API
│   ├── Controllers/              # CategoriesController, ListingsController
│   ├── Data/                     # AppDbContext (EF Core + SQLite)
│   ├── DTOs/                     # Request/response DTOs
│   ├── Models/                   # Category, Listing entities
│   └── Migrations/               # EF Core migrations
└── client-app/                   # React + TypeScript (Vite)
    └── src/
        ├── api/                  # Axios API client
        ├── components/           # Navbar, ListingCard
        ├── pages/                # HomePage, ListingDetailPage, CreateListingPage
        └── types/                # TypeScript interfaces
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

## Getting Started

### 1. Run the Backend API

```bash
cd FleaMarket.API
dotnet run
```

The API will start at `http://localhost:5014`. The SQLite database is automatically created with seed data on first run.

**API Endpoints:**

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/categories` | List all categories |
| GET | `/api/listings` | List listings (supports `?search=`, `?categoryId=`, `?status=`) |
| GET | `/api/listings/{id}` | Get a single listing |
| POST | `/api/listings` | Create a new listing |
| PUT | `/api/listings/{id}` | Update a listing |
| DELETE | `/api/listings/{id}` | Delete a listing |

### 2. Run the Frontend

```bash
cd client-app
npm install
npm run dev
```

The React app will start at `http://localhost:5173` and proxy API requests to `http://localhost:5014`.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core 9, EF Core 9, SQLite |
| Frontend | React 19, TypeScript, Vite, Tailwind CSS, React Router, Axios |
