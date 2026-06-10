# SpendGuard — Category Limit Tracker

A full-stack feature that lets users create category spending limits and compare them against activity records.

**Stack:** .NET 8 (ASP.NET Core Web API) · SQLite (EF Core) · Next.js 14 (React, TypeScript, Tailwind)

---

## Prerequisites

| Tool         | Version  |
|--------------|----------|
| .NET SDK     | 8.0+     |
| Node.js      | 18+      |
| npm          | 9+       |

---

## Setup & Run

### 1. Backend (.NET API)

```bash
cd backend/SpendGuard.Api

# Restore packages
dotnet restore

# Run (applies migrations + seeds data automatically on first start)
dotnet run
```

API will be available at **http://localhost:5000**  
Swagger UI: **http://localhost:5000/swagger**

> The SQLite database file (`spendguard.db`) is created automatically in the project directory on first run. No manual migration step needed.

---

### 2. Frontend (Next.js)

```bash
cd frontend

# Install dependencies
npm install

# Start dev server
npm run dev
```

Frontend will be available at **http://localhost:3000**

> The frontend proxies `/api/*` requests to the .NET backend at `http://localhost:5000` via `next.config.ts` rewrites. Both servers must be running.

---

### 3. Run Tests

```bash
cd backend

# Run all xUnit tests
dotnet test
```

---

## Project Structure

```
finzla-assessment/
├── backend/
│   ├── SpendGuard.Api/
│   │   ├── Controllers/
│   │   │   ├── LimitsController.cs        # GET/POST /limits
│   │   │   ├── ActivitiesController.cs    # GET /activities
│   │   │   └── LimitSummaryController.cs  # GET /limit-summary
│   │   ├── Data/
│   │   │   └── AppDbContext.cs            # EF Core DbContext + seed data
│   │   ├── DTOs/
│   │   │   └── DTOs.cs                   # Request/response records
│   │   ├── Models/
│   │   │   └── Models.cs                 # Domain entities
│   │   ├── Migrations/                   # EF Core migration (auto-applied)
│   │   └── Program.cs                    # App bootstrap
│   └── SpendGuard.Tests/
│       └── CoreTests.cs                  # xUnit tests (9 tests)
├── frontend/
│   └── app/
│       └── page.tsx                      # Dashboard UI
├── API_DOCS.md                           # API documentation
└── README.md
```

---

## Seed Data

The database is pre-seeded with 4 limits and 15 activities to demonstrate all three statuses:

| Category       | Limit    | Usage    | Status     |
|----------------|----------|----------|------------|
| Food & Dining  | ₦50,000  | ₦39,000  | ✅ On Track |
| Transport      | ₦20,000  | ₦18,200  | ⚠️ Warning  |
| Entertainment  | ₦15,000  | ₦18,000  | ❌ Exceeded |
| Shopping       | ₦30,000  | ₦13,500  | ✅ On Track |

---

## Explanation

The core challenge is straightforward: store limits, store activities, compute usage. I kept the solution minimal and honest to that shape.

The backend is three focused controllers, each owning one resource. The status logic lives in `LimitSummaryController` as a simple switch expression — no service layer abstraction because the app has one meaningful computation and adding indirection would obscure it. EF Core with SQLite handles persistence; migrations run automatically on startup so there's no manual setup step.

The frontend fetches from `/api/*` which Next.js proxies to the .NET backend — this avoids CORS complexity in development and is a single config line. The dashboard shows all summaries with expandable transaction lists and a modal for adding new limits.

## Assumptions

1. Activities are read-only mock data; the brief asks to "display" them, not create them via UI.
2. Usage is calculated across all activities for a category regardless of date — scoping by period (e.g. this month's spend) would require a date filter that the activity seed data doesn't cleanly support without more context.
3. One limit per category is a hard constraint — updating or deleting limits is out of scope per the brief's minimalism instruction.

## Decision Justifications

**1. .NET Minimal API vs Controller-based:**  
Chose controllers over Minimal API. For a project with distinct resources (limits, activities, summary) controllers give clearer file organisation and map naturally to REST conventions. Minimal API shines for 1–2 endpoints; here the structure earns its weight.

**2. EF Core migrations over raw SQL:**  
Running `db.Database.Migrate()` on startup means the database is always in sync with the model — zero manual steps for the reviewer to run the project. The trade-off is a slightly heavier dependency, but for a SQLite-backed app the overhead is negligible and the developer experience benefit is real.

## Rejected Alternative

**Node.js (Express) backend instead of .NET:**  
The brief lists .NET as an option and the assessment is from a company explicitly requesting it. Using Node.js would have been faster to scaffold but would miss the point of the evaluation. .NET's strong typing also makes the API contract (DTOs, model binding, response types) more explicit and self-documenting.

## Failure Scenario

**What happens if the SQLite file is deleted while the server is running?**  
Subsequent requests will throw `SqliteException: no such table`. The app would return 500s with no graceful degradation. In production this would be addressed by health checks that verify DB connectivity at startup and alerting on connection failures — for this scope, the `Migrate()` call on startup is sufficient since it recreates the DB and reseeds if the file is missing.
# finzla-test
