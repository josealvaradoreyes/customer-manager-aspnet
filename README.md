# Customer Manager (ASP.NET Core MVC + SQL Server)

Web application to register, browse, edit and delete customers stored in SQL Server, export them to **XML** and **JSON**, and load any XML or JSON file into a table whose columns are detected automatically.

Built as the final project of **Web Design** at Universidad Internacional de las Américas (Costa Rica), then cleaned up and refactored for this portfolio.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-MVC-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

![Customer list](docs/screenshots/clientes.png)

## Features

- **Customer CRUD** on SQL Server through **Entity Framework Core**, with server-side validation (data annotations) and client-side validation.
- **AJAX save:** the "new customer" form posts JSON with `fetch` and gets a JSON response. Duplicate IDs return `409 Conflict` with a readable message, and the request is protected with an **anti-forgery token** sent in a header.
- **Export** of all customers to `clientes_YYYYMMDD.xml` (LINQ to XML) or `clientes_YYYYMMDD.json` (`System.Text.Json`).
- **Dynamic XML and JSON viewers:** upload any file and the table builds its headers from the data itself. Handles JSON arrays or objects that wrap an array, and finds the record element in XML on its own. It never uses `innerHTML` for file content, so uploaded data can't inject HTML.
- **Instant search** over the customer table.
- **Calculator** with a hand-written expression parser (no `eval`): operator precedence, negative numbers, decimals, keyboard input, a color per operation and a SweetAlert2 warning on division by zero.

## Screenshots

| New customer (AJAX) | Export |
|---|---|
| ![New customer](docs/screenshots/nuevo-cliente.png) | ![Export](docs/screenshots/exportar.png) |

| Dynamic XML viewer | Calculator |
|---|---|
| ![XML viewer](docs/screenshots/visor-xml.png) | ![Calculator](docs/screenshots/calculadora.png) |

## Tech stack

ASP.NET Core 8 MVC · C# · Entity Framework Core · SQL Server / LocalDB · Razor · JavaScript (Fetch API) · Bootstrap 5 · SweetAlert2

## Project structure

```
CustomerManager/
  Controllers/
    ClientesController.cs   CRUD, AJAX endpoint, XML/JSON export
    HomeController.cs       Home, export page, viewers, calculator
  Data/AppDbContext.cs      EF Core context
  Models/Cliente.cs         Entity with validation rules
  Views/                    Razor views (Clientes, Home, Shared)
  appsettings.json          Connection string (no credentials in code)
database/
  create_database.sql       Creates Clientes2025 and the Clientes table with sample rows
samples/                    Example XML/JSON files to try the viewers
docs/screenshots/
```

## Run it locally

Requirements: .NET 8 SDK and SQL Server (LocalDB, Express or Developer).

```bash
# 1. Create the database
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database/create_database.sql

# 2. Run the app
cd CustomerManager
dotnet run
```

Open `http://localhost:5136`. To use another server, change `ConnectionStrings:DefaultConnection` in `appsettings.json`, or override it with an environment variable without editing files:

```bash
export ConnectionStrings__DefaultConnection="Server=...;Database=Clientes2025;..."
```

## What I changed after the course

- Moved the connection string out of the `DbContext` and into configuration.
- Removed the duplicate customer model, test pages and build folders; renamed the project and namespace.
- Replaced string results (`"éxito"` / `"falso"`) with proper HTTP status codes and JSON messages, and added anti-forgery protection and duplicate-ID handling to the AJAX endpoint.
- Rewrote the calculator without `eval()` and fixed division-by-zero detection (the old check also blocked valid operations like `8/0.5`).
- Made the SQL script match the entity model so the project runs from a clean clone.

## Team

José Daniel Alvarado Reyes, José Andrés Jiménez Valerio, Fabián Alemán Madriz and Brayan Lazo Moran.
Course professor: Luis Delgado Durán.
