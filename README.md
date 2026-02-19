# Test Taking System

A simple quiz application with personalized study recommendations.

## Tech Stack

### Backend
- **Language**: C# .NET Core 8.0
- **Database**: SQLite with Entity Framework Core
- **API**: RESTful with Swagger docs

### Frontend
- **Framework**: React 18
- **Build Tool**: Vite
- **Styling**: CSS

## Prerequisites

Install these tools:

### .NET SDK 8.0
```bash
sudo apt install dotnet-sdk-8.0
dotnet --version  # Verify installation
```

### Node.js 18+
```bash
curl -fsSL https://deb.nodesource.com/setup_18.x | sudo -E bash -
sudo apt-get install -y nodejs
node --version  # Verify installation
```

## How to Run

### Backend (Terminal 1)
```bash
cd Backend
dotnet restore
dotnet run
```
✅ Backend runs at: http://localhost:5000

### Frontend (Terminal 2)
```bash
cd Frontend
npm install
npm run dev
```
✅ Frontend runs at: http://localhost:3000

## How to Test

1. Open browser: http://localhost:3000
2. Click "Start Test"
3. Answer all 10 questions
4. Click "Submit Test"
5. View your score and study recommendation

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/test/start` | Start a new test |
| POST | `/api/test/{id}/submit` | Submit answers |
| GET | `/api/test/{id}/results` | Get detailed results |

**Swagger UI**: http://localhost:5000/swagger

## Recommendation Algorithm

The system recommends one concept based on missed questions:

1. Count how often each concept appears in incorrect answers
2. Recommend the most frequent concept
3. If tied, choose alphabetically

**Example**: If you miss questions testing concepts A, A, B → Recommends A

## Database

- **Type**: SQLite (file: `Backend/tutor.db`)
- **Tables**: TestAttempts, UserAnswers
- **Auto-created** on first run

## Features

✅ Take a 10-question quiz  
✅ Submit and see your score  
✅ View correct/incorrect answers  
✅ Get personalized study recommendation  
✅ All data stored in SQLite database

## Project Decisions

**Why these technologies?**
- .NET Core: Cross-platform, fast, great tooling
- SQLite: Zero config, portable
- React: Modern, simple, fast development
- Vite: Fast dev server

**What's missing?**
- User authentication (single user assumed)
- Unit tests (time constraint)
- Advanced UI styling

**Future improvements:**
- Add user accounts
- Better recommendation algorithm (ML, spaced repetition)
- Unit and integration tests

## Troubleshooting

**Backend won't start:**
```bash
dotnet --version  # Check installation
kill $(lsof -t -i:5000)  # Free port 5000
```

**Frontend won't start:**
```bash
node --version  # Check installation
kill $(lsof -t -i:3000)  # Free port 3000
```

**CORS errors:**
- Make sure backend is running first
- Check browser console

---

## Quick Reference

- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5000/api
- **Swagger**: http://localhost:5000/swagger
- **Database**: `Backend/tutor.db`
