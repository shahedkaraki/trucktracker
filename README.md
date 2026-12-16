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

3. Set the JWT key in user secrets (any long random text, at least 32 characters). `appsettings.Example.json` lists every setting the project needs:

   ```powershell
   dotnet user-secrets set "Jwt:Key" "YOUR_LONG_RANDOM_KEY"
   ```

4. Create the database. This creates every table and loads the roles, the admin and the demo data (the seeder runs once, on an empty database):

   ```powershell
   dotnet ef database update --project ../TruckTracker.Infrastructure --startup-project .
   ```

   In Visual Studio you can run `Update-Database` in the Package Manager Console instead (default project `TruckTracker.Infrastructure`, startup project `TruckTracker.API`).

5. Run the API:

   ```powershell
   dotnet run --launch-profile http
   ```

6. Open Swagger at <http://localhost:5231/swagger>, click Authorize and paste the token from `POST /api/auth/login`.

## Demo logins

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@trucktrack.local` | `Admin@123` |
| Dispatcher | `sara.dispatcher@trucktrack.local`, `omar.dispatcher@trucktrack.local` | `Demo@123` |
| Driver | `ahmad.driver@`, `yazan.driver@`, `khaled.driver@`, `mahmoud.driver@`, `fadi.driver@`, `rami.driver@` + `trucktrack.local` | `Demo@123` |

The demo data has 6 trucks, 4 customers, 10 zones and 52 trips over the last 30 days with pings and alerts.

## Notes

- Zone types are `Warehouse`, `Restricted` and `Delivery` (the brief calls the last one `Customer`).
- Uploaded images are saved under `TruckTracker.API/wwwroot/images`; the folder is created on start.

## Error format

All errors return one ProblemDetails shape (`status`, `title`, `detail`, and `errors` for validation failures). Custom exceptions: `NotFoundException` (404), `BadRequestException` (400), `ConflictException` (409), `ForbiddenException` (403).

## Adding your module

Entity + enum in Core → interface in Core → `IEntityTypeConfiguration<T>` in `Infrastructure/Data/Configurations` (picked up automatically) → repository/service in Infrastructure → controller in API. Register your services in `Program.cs`.
