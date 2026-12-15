# EmployeeManagerApp — Activity 6

ASP.NET Core MVC employee management system using Entity Framework Core and SQL Server.

## Requirements

- .NET 8 SDK
- Visual Studio Code
- C# Dev Kit extension (recommended)
- SQL Server Express LocalDB (or SQL Server Express)

## 1. Open the project

Extract the ZIP, open the `EmployeeManagerApp` folder in VS Code, then open **Terminal → New Terminal**.

## 2. Check LocalDB

Run:

```powershell
sqllocaldb info
```

If `MSSQLLocalDB` is listed, start it:

```powershell
sqllocaldb start MSSQLLocalDB
```

If `sqllocaldb` is not recognized, install SQL Server Express LocalDB:
https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb

The default connection string is in `appsettings.json`:

```text
Server=(localdb)\MSSQLLocalDB;Database=EmployeeManagerDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

If you use SQL Server Express instead, change `DefaultConnection` to your actual instance, for example:

```text
Server=.\SQLEXPRESS;Database=EmployeeManagerDB;Trusted_Connection=True;TrustServerCertificate=True
```

## 3. Restore packages and install EF CLI

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.0
```

If `dotnet-ef` is already installed, update it:

```bash
dotnet tool update --global dotnet-ef --version 8.0.0
```

## 4. Create the database

Run these commands from the folder containing `EmployeeManagerApp.csproj`:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The database `EmployeeManagerDB` and table `Employees` will be created in LocalDB.

## 5. Run the website

```bash
dotnet run
```

Open the HTTPS or HTTP localhost URL printed in the terminal. The app opens on the Employees page. You can create, view, edit, and delete employee records.

## 6. Verify the database

In SQL Server Management Studio, connect to:

```text
(localdb)\MSSQLLocalDB
```

Then expand:

`Databases → EmployeeManagerDB → Tables → dbo.Employees`

Right-click `dbo.Employees` and choose **Select Top 1000 Rows**.

## Included features

- Employee model with validation: Id, FullName, Department, Salary
- EF Core database context
- SQL Server connection string
- Employee CRUD controller
- Index, Create, Details, Edit, and Delete views
- Responsive CSS styling

## Troubleshooting

- `sqllocaldb` not recognized: install SQL Server Express LocalDB.
- Cannot connect / SQL Server Error 2: confirm LocalDB is installed and `sqllocaldb start MSSQLLocalDB` succeeds; verify the connection string matches the installed SQL instance.
- `dotnet ef` not found: install the global tool and reopen the terminal.
- Package restore/build errors: run `dotnet --info` and confirm the .NET 8 SDK is installed.
