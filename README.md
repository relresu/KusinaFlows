# KusinaFlow Inventory Management System

A full-stack inventory management application with stock tracking, expense reporting, and PDF report generation.

## Architecture

- **Backend**: ASP.NET Core Web API (.NET 10) running on `http://localhost:5244`
- **Frontend**: Vanilla HTML/CSS/JavaScript
- **Reports**: Generated using QuestPDF (Community License)

## Quick Start

### Prerequisites
- .NET 10 SDK
- Python 3.6+ (for serving frontend) OR any local HTTP server

### 1. Start the Backend

```bash
cd backend
dotnet run --project backend.csproj
```

The backend will be available at `http://localhost:5244`

### 2. Start the Frontend

**Option A: Using Python (Recommended)**

```bash
cd frontend
python -m http.server 5500
```

Then open `http://localhost:5500` in your browser.

**Option B: Using VS Code Live Server**

Install the "Live Server" extension and right-click `frontend/index.html` → "Open with Live Server".

**Important**: Do NOT open `frontend/index.html` directly with `file://` in your browser. The CORS policy requires the frontend to be served over HTTP.

## Features

- **Inventory Management**: Add, edit, and track inventory items with batches
- **Stock Movement Tracking**: Record stock-in and stock-out transactions
- **Expense Reporting**: Log and track supplier expenses
- **PDF Reports**: Generate inventory, stock movement, and expense reports
- **Role-Based Access**: Manager and employee user roles with restricted features

## Report Generation

Click any of these buttons to generate a date-range filtered PDF report:

- **Generate Reports** → Inventory Report (PDF)
- **Financial Reports** → Expense Report (PDF)
- **Stock History** → Stock Movement Report (PDF)

## Troubleshooting

### "Error generating reports" / PDF not downloading
- Ensure **both** backend and frontend are running
- Verify backend is on `http://localhost:5244`
- Check browser console (F12) for detailed errors
- Frontend must be served over HTTP, not `file://`

### Backend won't start
- Check if port `5244` is already in use: `netstat -a -n -o | findstr 5244`
- Kill the conflicting process or change the port in `backend/Properties/launchSettings.json`

### CORS errors in console
- If you changed the port, update `frontend/script.js` line 13: `const apiBaseUrl = "http://localhost:5244"`

## Development

- Backend: `backend/` folder
- Frontend: `frontend/` folder
- Reports: `backend/Reports/` folder

Run tests and build:
```bash
dotnet build backend
```

## License

Community License (QuestPDF)
