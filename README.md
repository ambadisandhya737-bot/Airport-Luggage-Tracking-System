# Full-Stack .NET & Angular Projects

This repository contains two full-stack **ASP.NET Core (.NET 10) Web API + Angular 22** projects and a C# console app.

## Project Structure

```text
ambadisandhya/
├── AirportLuggageTrakingSystem1/   # C# console app (in-memory)
│   └── Program.cs
├── Backend/
│   ├── AirportAPI/                 # .NET 10 Web API (port 5300)
│   └── TodoAPI/                    # .NET 10 Web API (port 5200)
└── Frontend/
    ├── airport-angular/            # Angular 22 app (port 4300)
    └── todo-angular/               # Angular 22 app (port 4200)
```

---

## 1. Airport Luggage Tracking System (Web App)

Track, add, modify, search, filter, and delete passenger luggage with validation for `TAG-101`, flight numbers (`AI/6E/UK/SG-202`), cities, weight (`0–50 kg`), status, email, and date.

### Run Backend (`http://localhost:5300`)
```powershell
dotnet run --project Backend\AirportAPI --launch-profile http
```

### Run Frontend (`http://localhost:4300`)
```powershell
npm.cmd --prefix Frontend\airport-angular install
npm.cmd --prefix Frontend\airport-angular start
```

Open **http://localhost:4300** in your browser.

### API Endpoints
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/health` | Health check |
| `GET` | `/api/luggage/meta` | Supported cities and statuses |
| `GET` | `/api/luggage?status=&search=` | List/filter luggage records |
| `GET` | `/api/luggage/{id}` | Get a single luggage record |
| `POST` | `/api/luggage` | Add a luggage record |
| `PUT` | `/api/luggage/{id}` | Update a luggage record |
| `DELETE` | `/api/luggage/{id}` | Delete a luggage record |

---

## 2. Airport Luggage Tracking System (Console App)

In-memory C# console version with all validations and starter records pre-loaded (no SQL Server required).

```powershell
dotnet run --project AirportLuggageTrakingSystem1
```

---

## 3. TODO Project (Web App)

Manage daily tasks with priorities, inline editing, completion toggles, and status filters.

### Run Backend (`http://localhost:5200`)
```powershell
dotnet run --project Backend\TodoAPI --launch-profile http
```

### Run Frontend (`http://localhost:4200`)
```powershell
npm.cmd --prefix Frontend\todo-angular install
npm.cmd --prefix Frontend\todo-angular start
```

Open **http://localhost:4200** in your browser.

### API Endpoints
| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/health` | Health check |
| `GET` | `/api/todos?status=all\|active\|completed` | List todos |
| `GET` | `/api/todos/{id}` | Get a single todo |
| `POST` | `/api/todos` | Create a todo |
| `PUT` | `/api/todos/{id}` | Update a todo |
| `PATCH` | `/api/todos/{id}/toggle` | Toggle completion status |
| `DELETE` | `/api/todos/{id}` | Delete a todo |
| `DELETE` | `/api/todos/completed` | Delete all completed todos |
