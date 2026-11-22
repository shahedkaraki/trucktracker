# TruckTrack

Truck Tracking & Dispatch System (Dalil Academy final project). ASP.NET Core Web API (.NET 10) + EF Core + PostgreSQL, built with Onion architecture:

- `TruckTracker.API` – controllers, middleware, Program.cs (references Core and Infrastructure)
- `TruckTracker.Core` – entities, enums, DTOs, interfaces, validators, exceptions (references nothing)
- `TruckTracker.Infrastructure` – `AppDbContext`, configurations, repositories, services (references Core)

## Backend setup

Requirements: .NET 10 SDK and PostgreSQL running locally.

1. Clone the repo and open a terminal in `TruckTracker/TruckTracker.API`.
2. Store your connection string in user secrets (never commit it):

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=TruckTrackerDB;Username=postgres;Password=YOUR_PASSWORD"
   ```

3. See `appsettings.Example.json` for every setting the project needs (connection string, JWT, SMTP). Set the JWT and SMTP values with `dotnet user-secrets set` the same way when those features are added.
4. Run the API:

   ```powershell
   dotnet run --launch-profile http
   ```

5. Open Swagger at <http://localhost:5231/swagger>.

## Error format

All errors return one ProblemDetails shape (`status`, `title`, `detail`, and `errors` for validation failures). Custom exceptions: `NotFoundException` (404), `BadRequestException` (400), `ConflictException` (409), `ForbiddenException` (403).

## Adding your module

Entity + enum in Core → interface in Core → `IEntityTypeConfiguration<T>` in `Infrastructure/Data/Configurations` (picked up automatically) → repository/service in Infrastructure → controller in API. Register your services in `Program.cs`.
