# Concrete Delivery

Concrete Delivery is a .NET 11 server-rendered Blazor application for scheduling and managing concrete delivery orders and truck mixers. It uses ASP.NET Core Identity for authentication and role-based authorization and Entity Framework Core with SQLite for persistent data storage.

## Features

- Create, view, edit, and delete delivery orders.
- View truck mixer capacity, availability time, and available days.
- Filter eligible trucks by order quantity and schedule.
- Display times in GMT+7 but saving in UTC.
- Authenticate users with ASP.NET Core Identity.
- Restrict pages and actions by user role.
- Automatically apply EF Core migrations and seed accounts, trucks, and sample orders at startup.
- Run in Docker with SQLite stored in a persistent named volume.

## User Roles
Admin and Create, view, edit, delete both delivery orders and truck mixers but can also register new users.
Dispatcher can create, view, edit, and delete delivery orders but can only view truck mixers.
Trucker can only view delivery orders and truck mixers.

The delivery and truck mixer data are also protected by page-level authorization. Unauthenticated users are directed to the login page.

## Demo Accounts

The application creates these accounts on startup:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `Admin@example.com` | `Admin@123456` |
| Dispatcher | `Dispatcher@example.com` | `Dispatcher@123456` |
| Trucker | `Trucker@example.com` | `Trucker@123456` |

> [!WARNING]
> These accounts are intended for local development and demonstrations ONLY.

## Run with Docker Compose

The supported container setup maps the application to port `8080` and stores SQLite data in the `concrete-delivery-data` volume.

```powershell
docker compose up --build
```

Open [http://localhost:8080](http://localhost:8080) and sign in with one of the demo accounts.

Stop the containers while retaining the database volume:

```powershell
docker compose down
```

To stop the containers and delete the persisted database, remove the named volume as well:

```powershell
docker compose down --volumes
```

## Run Locally

Prerequisites:

- .NET SDK 11.0
- Docker Desktop, only when using the containerized setup

Start the application:

```powershell
dotnet restore
dotnet run
```

Use the HTTP or HTTPS URL reported in the terminal. The local launch profiles use `http://localhost:5039` and `https://localhost:7257` by default.

The local SQLite database is configured as `ConcreteDelivery.db` in `appsettings.json`.

## Running Tests

The test project uses xUnit v3 with the Microsoft Testing Platform runner:

```powershell
dotnet run --project .\Test\Concrete_DO_TEST\Concrete_DO_TEST.csproj
```

Tests cover required delivery-order fields, positive quantities, truck capacity, weekday/weekend availability, and availability start times.

## Delivery Validation

When an order is created or updated, the service validates the selected truck mixer before saving:

- A truck may be optional, but an assigned truck must exist.
- The order quantity must be greater than zero.
- The order quantity cannot exceed the selected truck's capacity.
- The order date must match the truck's weekday, weekend, or daily availability setting.
- The order time cannot be earlier than the truck's configured availability time.

UI values are entered and displayed in GMT+7. EF Core stores delivery times in UTC. `TimeHelper` converts values in both directions so display and persistence remain consistent.

## Seeded Data

Startup performs database migration and seeding automatically:

- Three roles: `Admin`, `Dispatcher`, and `Trucker`
- One account for each role
- Three truck mixers with different capacities and availability schedules
- Three sample delivery orders

Truck and order seed records are only added when their corresponding records do not already exist so the next startup will not overwrite existing data.

## Project Structure

| Path | Purpose |
| --- | --- |
| `Components/` | Blazor layouts, account components, and application pages |
| `Components/Pages/DeliveryOrderPages/` | Delivery order index, create, edit, details, and delete pages |
| `Components/Pages/TruckMixerPages/` | Read-only truck mixer overview |
| `Components/Account/` | ASP.NET Core Identity pages and authentication support |
| `Models/` | a schema of delivery orders and truck mixers for create table definitions in the database |
| `Data/` | a seed data provider for initializing the database with sample data |
| `Services/` | Database operations and delivery-order business validation |
| `Helpers/` | GMT+7 and UTC conversion helpers |
| `Migrations/` | EF Core database schema migrations |
| `Test/Concrete_DO_TEST/` | xUnit validation and eligibility tests |

## Architecture

- **Presentation:** Server-side Blazor components render the application UI and Razor components.
- **Identity:** ASP.NET Core Identity provides login, account management, roles, and authorization.
- **Services:** Scoped delivery and truck services isolate database operations and validation logic.
- **Data:** `ApplicationDbContext` combines Identity stores with delivery and truck entities.
- **Persistence:** SQLite stores the Identity, delivery, and truck data.
- **Deployment:** Docker Compose runs the published app on Linux and mounts persistent SQLite storage at `/app/data`.

## Configuration

The Docker Compose file sets the production database connection string to:

```text
Data Source=/app/data/ConcreteDelivery.db
```

For local execution, the default connection string is read from `appsettings.json`:

```text
Data Source=ConcreteDelivery.db
```

Environment-specific overrides can be supplied using standard ASP.NET Core configuration environment variables.

## Swagger

Since this is a server-rendered Blazor application, Swagger is not needed but we have included it for demonstration purposes. The Swagger UI is available at `/swagger` when running the application locally or in Docker.