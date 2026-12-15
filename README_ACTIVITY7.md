# Activity 7 — Employee Management System + NUnit Unit Tests

This ZIP contains the Activity 6 EmployeeManagerApp MVC application, updated for Activity 7, plus an NUnit test project.

## What's included

- `EmployeeManagerApp/` — ASP.NET Core MVC app using EF Core and SQL Server
- `EmployeeManagerApp/Models/Employee.cs` — includes `CalculateAnnualBonus()`
- `EmployeeManagerApp.Tests/` — NUnit test project referencing the main app
- `EmployeeManagerApp.sln` — solution containing both projects

## Activity 7 business logic

`CalculateAnnualBonus()` returns 10% of the employee's salary. It throws `ArgumentException` when salary is negative.

## Open in VS Code

1. Extract the ZIP.
2. Open the extracted `Activity7_EmployeeManagerApp` folder in VS Code.
3. Open Terminal → New Terminal at the folder containing `EmployeeManagerApp.sln`.
4. Restore packages:

```powershell
dotnet restore
```

## Run the NUnit tests

```powershell
dotnet test
```

Expected: both tests pass:
- `CalculateAnnualBonus_ValidSalary_ReturnsTenPercent`
- `CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException`

The tests use NUnit 3 so `Assert.AreEqual` from the lab handout is supported.

## Run the web application

The main project is inside the `EmployeeManagerApp` subfolder. From the solution root:

```powershell
dotnet run --project .\EmployeeManagerApp\EmployeeManagerApp.csproj
```

To use the SQL Server database, ensure SQL Server LocalDB is installed and running, then from the solution root run:

```powershell
dotnet ef database update --project .\EmployeeManagerApp\EmployeeManagerApp.csproj
```

If migrations have not yet been created, create one first:

```powershell
dotnet ef migrations add InitialCreate --project .\EmployeeManagerApp\EmployeeManagerApp.csproj
```

## Important

The ZIP includes source code and tests, not your local SQL Server database or machine-specific runtime installations. The first `dotnet restore` and `dotnet test` require an internet connection to download NuGet packages.
