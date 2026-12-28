# TODO Project (.NET Web API + Angular)

A full-stack TODO application built with **ASP.NET Core (.NET 10) Web API** and **Angular 22**.

## Project Structure

```text
ambadisandhya/
├── Backend/
│   └── TodoAPI/               # .NET 10 minimal Web API (port 5200)
│       ├── Models/TodoItem.cs
│       ├── Services/TodoStore.cs
│       ├── Properties/launchSettings.json
│       └── Program.cs
└── Frontend/
    └── todo-angular/          # Angular 22 standalone app (port 4200)
        └── src/app/
            ├── models/todo.model.ts
            ├── services/todo.service.ts
            ├── app.config.ts
            ├── app.ts
            ├── app.html
            └── app.css
```

## How to Run

### 1. Start the Backend (`TodoAPI`)
Open a PowerShell terminal:

```powershell
cd C:\Github\ambadisandhya\Backend\TodoAPI
dotnet run --launch-profile http
```

The API runs at `http://localhost:5200`.

> If port `5200` is already in use, stop the process first:
> ```powershell
> Get-NetTCPConnection -LocalPort 5200 -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique | ForEach-Object { Stop-Process -Id $_ -Force }
> ```

### 2. Start the Frontend (`todo-angular`)
Open a second PowerShell terminal (use `npm.cmd` if PowerShell script execution is disabled):

```powershell
cd C:\Github\ambadisandhya\Frontend\todo-angular
npm.cmd install
npm.cmd start
```

Open `http://localhost:4200` in your browser.

## API Endpoints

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
