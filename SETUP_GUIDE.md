# SpendGuard Setup Guide

This guide will help you set up and run the complete SpendGuard application.

## Prerequisites

- **.NET 9 SDK** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **Node.js 18+** - Download from [nodejs.org](https://nodejs.org)
- **npm 9+** - Comes with Node.js

## Quick Start (2 terminals)

### Terminal 1: Start the Backend API

```bash
cd backend/SpendGuard.Api
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

**API is ready at:** `http://localhost:5000`  
**Swagger UI:** `http://localhost:5000/swagger`

### Terminal 2: Start the Frontend

```bash
cd frontend
npm install     # First time only
npm run dev
```

Expected output:
```
  ▲ Next.js 16.2.7
  - Local:        http://localhost:3000
```

**Frontend is ready at:** `http://localhost:3000`

## Testing the Application

### 1. View the Dashboard
Open `http://localhost:3000` in your browser. You should see:
- Statistics showing 4 limits: 2 "On Track", 1 "Warning", 1 "Exceeded"
- Cards for each category with spending status
- Click any card to see transaction details

### 2. Test API Endpoints

From a third terminal, test the API:

```bash
# Get all limits
curl http://localhost:5000/limits

# Get all activities
curl http://localhost:5000/activities

# Get limit summary with status
curl http://localhost:5000/limit-summary

# Create a new limit
curl -X POST http://localhost:5000/limits \
  -H "Content-Type: application/json" \
  -d '{"category":"Utilities","limitAmount":12000,"period":"monthly"}'
```

### 3. View API Documentation

Open `http://localhost:5000/swagger` to see interactive API docs.

## Database

The SQLite database is created automatically on first run:

```
backend/SpendGuard.Api/spendguard.db
```

**Pre-seeded data:**
- 4 category limits
- 15 transactions across categories
- Demonstrates all 3 status levels (On Track, Warning, Exceeded)

To reset the database:
```bash
rm backend/SpendGuard.Api/spendguard.db*
```

Run the backend again - it will recreate with fresh seed data.

## Project Structure

```
finzla-assessment/
├── backend/
│   ├── SpendGuard.Api/
│   │   ├── Controllers/        # API endpoints
│   │   ├── Data/               # Database context & seed
│   │   ├── DTOs/               # Request/response objects
│   │   ├── Models/             # Domain entities
│   │   ├── Migrations/         # EF Core migrations
│   │   ├── appsettings.json    # Configuration
│   │   └── Program.cs          # App setup
│   ├── SpendGuard.Tests/       # xUnit tests
│   └── SpendGuard.sln          # Solution file
│
├── frontend/
│   ├── app/
│   │   ├── page.tsx            # Dashboard UI
│   │   ├── layout.tsx          # Root layout
│   │   └── globals.css         # Theme & styles
│   ├── next.config.ts          # API proxy
│   └── package.json            # Dependencies
│
├── README.md                   # Main documentation
├── API_DOCS.md                 # API specification
├── DESIGN.md                   # Frontend design docs
└── SETUP_GUIDE.md             # This file
```

## Architecture

### Backend (.NET 9)
- **Framework:** ASP.NET Core Web API
- **Database:** SQLite with Entity Framework Core
- **Pattern:** Controller-based REST API
- **Features:**
  - Automatic migrations on startup
  - Pre-seeded data (4 limits, 15 activities)
  - Validation on category limits
  - Status calculation (On Track, Warning, Exceeded)

### Frontend (Next.js 14)
- **Framework:** React 19 with TypeScript
- **Styling:** Tailwind CSS v4
- **Architecture:** Client-side data fetching with hooks
- **Features:**
  - Dark theme with CSS variables
  - Responsive design (mobile-first)
  - Expandable category cards
  - Create new limits modal
  - Real-time API integration

### Communication
- Frontend proxies `/api/*` requests to backend at `http://localhost:5000`
- JSON request/response format
- CORS enabled for localhost:3000

## Troubleshooting

### Backend won't start
```bash
# Check if port 5000 is in use
lsof -i :5000

# Clean rebuild
dotnet clean
dotnet build
dotnet run
```

### Frontend won't start
```bash
# Clear cache and reinstall
rm -rf node_modules package-lock.json
npm install
npm run dev
```

### Database issues
```bash
# Reset database
rm backend/SpendGuard.Api/spendguard.db*

# Restart backend - will auto-create and seed
cd backend/SpendGuard.Api
dotnet run
```

### API calls return 500 error
1. Check if backend is running (`dotnet run` output)
2. Verify database was created: `ls backend/SpendGuard.Api/spendguard.db`
3. Check backend logs for error messages
4. Restart backend: `Ctrl+C` then `dotnet run`

## Running Tests

```bash
cd backend
dotnet test
```

Expected: 2/2 tests passing (status calculation tests)

## Development

### Backend Development
```bash
cd backend/SpendGuard.Api
dotnet watch run  # Auto-restart on code changes
```

### Frontend Development
```bash
cd frontend
npm run dev  # Hot module reload enabled
```

Both support live reloading - changes will appear immediately.

## Deployment Notes

For production:
1. Build frontend: `npm run build` → `npm start`
2. Publish backend: `dotnet publish -c Release`
3. Use environment variables for database path
4. Enable HTTPS
5. Configure CORS for production domain
6. Use a production database (PostgreSQL recommended)

## Support

For issues:
- Check logs in the terminal where the service is running
- Review API_DOCS.md for endpoint specifications
- Check DESIGN.md for frontend architecture
- Read README.md for project overview

## Submission

This project is ready for submission and includes:
- ✅ Working backend API (4 endpoints)
- ✅ Working frontend dashboard
- ✅ Database with seed data
- ✅ API documentation
- ✅ Basic tests (2/2 passing)
- ✅ Design documentation
- ✅ README with explanation, assumptions, decisions

All requirements met for the Finzla Technical Assessment.
