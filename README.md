# BookApp

The goal of BookApp is to provide a digital platform for students that helps them discover, discuss and acquire helpful books for the subject topics their college courses follow.

## Features

* Search for books filtered by subject topic
* Create reading lists with tracked progress
* Receive app-generated book recommendations based on reading history and marked interests
* Mark recommendations as good or bad (+/-)
* Write reviews and rate books they have read
* Comment on other students' reviews to encourage discussion
* Borrow books directly from other students through borrowing requests, which can be altered, accepted or declined
* Edit profile appearance, interests and other information in the user settings

## Getting Started

### Prerequisites

* [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
* SQL Server (LocalDB, Express or Developer) and, optionally, SSMS to view the database
* Visual Studio 2022 (or another IDE of your choice)
* The EF Core tool: `dotnet tool install --global dotnet-ef --version "9.*"`

### Solution structure

| Project | Responsibility | References |
|---|---|---|
| `BookApp.Contracts` | Request/response DTOs and validation rules shared by the API and the Client | none |
| `BookApp.Domain` | Entities, enums, repository interfaces and the read models they return (`Models/`) | none |
| `BookApp.Application` | Services (business logic), mappings and password hashing | Contracts, Domain |
| `BookApp.DAL` | EF Core `DbContext`, entity configurations, migrations, repository implementations, Development sample data | Domain |
| `BookApp.API` | ASP.NET Core Web API: controllers, cookie authentication, composition root | Application, DAL, Contracts |
| `BookApp.Tests` | Unit and integration tests | API, Application, DAL, Domain, Contracts |
| `Client` | Blazor WebAssembly frontend | Contracts |

### Dependencies

NuGet restores these automatically when you build, so you don't need to install them manually:

* `BookApp.Contracts`: none
* `BookApp.API`: Microsoft.AspNetCore.OpenApi, Swashbuckle.AspNetCore.SwaggerUI, Microsoft.EntityFrameworkCore.Design
* `BookApp.Application`: BCrypt.Net-Next, Microsoft.Extensions.DependencyInjection.Abstractions
* `BookApp.DAL`: Microsoft.EntityFrameworkCore.SqlServer
* `BookApp.Tests`: xunit, Microsoft.AspNetCore.Mvc.Testing, Microsoft.EntityFrameworkCore.InMemory

### Connection string (User Secrets)

The connection string is not stored in the repository. Each developer sets their own:

1. In Visual Studio, right-click the **BookApp.API** project and choose **Manage User Secrets**.
2. Paste the following between the existing `{}` brackets, replacing the server name and database name to your own:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YourServerName;Database=DatabaseName;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Examples of `YourServerName`: `(localdb)\\MSSQLLocalDB` or `localhost\\SQLEXPRESS`.
In JSON the backslash must be doubled (`\\`).

Alternatively, use the terminal from the folder with `BookApp.sln`:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=DatabaseName;Trusted_Connection=True;TrustServerCertificate=True" --project BookApp.API
```

### Migrations

After setting the connection string, create the database from the existing migrations:

Migrations live in `BookApp.DAL`, while `BookApp.API` is the startup project:

```bash
dotnet ef database update --project BookApp.DAL --startup-project BookApp.API
```

To add a new migration after changing an entity:

```bash
dotnet ef migrations add MigrationName --project BookApp.DAL --startup-project BookApp.API
dotnet ef database update --project BookApp.DAL --startup-project BookApp.API
```

### Running the application

The solution has two projects that must run at the same time: **BookApp.API** (backend) and **Client** (Blazor WebAssembly frontend). Run each in its own terminal from the folder with `BookApp.sln`:

```bash
dotnet run --project BookApp.API
dotnet run --project Client
```

or in Visual Studio right-click the solution, choose **Configure Startup Projects**, select **Multiple startup projects** and set both **BookApp.API** and **Client** to **Start**.

| Project | URL |
|---|---|
| BookApp.API (Swagger UI) | `http://localhost:5163/swagger` |
| Client | `http://localhost:5218` |

These ports are fixed in each project's `Properties/launchSettings.json`. If you change one, also update:

* `Client/wwwroot/appsettings.json` → `ApiBaseUrl` (where the client sends requests)
* `BookApp.API/appsettings.json` → `Cors:AllowedOrigins` (which client address the API accepts)

### Sample data (Development only)

When **BookApp.API** starts in the Development environment and the `Books` table is empty, it adds sample books with authors, course topics, ratings and borrowable copies, so search, filtering and sorting can be tried right away. It also adds three demo users (`demo_ana`, `demo_ivo`, `demo_petra`) with the password `Demo1234`.

Apply the migrations first with `dotnet ef database update --project BookApp.DAL --startup-project BookApp.API` (see Migrations): the sample data is skipped while migrations are pending. It is never added in tests or other environments and is not part of any migration.

## Git workflow

* `main` is protected: direct pushes are blocked, and all changes go through a pull request with at least one review.
* Update `main` before starting a task: `git checkout main`, then `git pull`.
* Create one branch per task from the updated `main` and switch to it with `git checkout -b feature/SCRUM-108-users-migration`. Name it after the Jira key. Jira is not connected to GitHub yet, but the key links each branch and PR to its ticket and makes later review and tracking easier.
* Use short imperative commit messages e.g. `Add Users migration`.
* Push your feature branch (`git push -u origin <branch-name>`) and open a pull request into `main`. Put the Jira key in the PR title and describe what changed.
* After the review and approval, merge the pull request, delete the branch, and run `git pull` on `main`.