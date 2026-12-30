<div align="center">

# 🚚 TruckTrack

### Truck Tracking & Dispatch System — Angular web app (*Roadsight*) and ASP.NET Core API

*Dalil Academy final project · Software Beyond Borders*

![Angular](https://img.shields.io/badge/Angular-22-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10%20Code%20First-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Npgsql-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-Real--time-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Bearer%20Auth-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)

![FluentValidation](https://img.shields.io/badge/FluentValidation-12.2-FF6F00?style=flat-square)
![MailKit](https://img.shields.io/badge/MailKit-5.1-0078D4?style=flat-square)
![QuestPDF](https://img.shields.io/badge/QuestPDF-2026.9-D32F2F?style=flat-square)
![ClosedXML](https://img.shields.io/badge/ClosedXML-0.105-217346?style=flat-square&logo=microsoftexcel&logoColor=white)
![BCrypt](https://img.shields.io/badge/BCrypt.Net--Next-4.2-8A2BE2?style=flat-square)
![Swashbuckle](https://img.shields.io/badge/Swashbuckle-10.3-85EA2D?style=flat-square)
![Architecture](https://img.shields.io/badge/Architecture-Onion-blueviolet?style=flat-square)
![Tests](https://img.shields.io/badge/Roles-Admin%20%7C%20Dispatcher%20%7C%20Driver-informational?style=flat-square)
![Rate limiting](https://img.shields.io/badge/Rate%20limiting-429%20Too%20Many%20Requests-critical?style=flat-square)

</div>

---

## 📑 Table of contents

1. [Overview](#-overview)
2. [Features](#-features) · [Web app screens](#-web-app-screens)
3. [Tech stack](#-tech-stack)
4. [Architecture](#-architecture)
5. [Data model](#-data-model)
6. [Workflows](#-workflows)
7. [Real-time updates (SignalR)](#-real-time-updates-signalr)
8. [Roles and permissions](#-roles-and-permissions)
9. [API reference](#-api-reference)
10. [Cross-cutting concerns](#-cross-cutting-concerns)
11. [Getting started](#-getting-started)
12. [Configuration](#-configuration)
13. [Demo data and logins](#-demo-data-and-logins)
14. [GPS simulator](#-gps-simulator)
15. [Try the full journey](#-try-the-full-journey)
16. [Project structure](#-project-structure)
17. [Team workflow](#-team-workflow)
18. [Contributors](#-contributors)
19. [Notes](#-notes)

---

## 🌍 Overview

Small transport companies often dispatch trucks by phone and WhatsApp. Dispatchers do not know where a truck is, customers keep calling to ask when their goods will arrive, and nobody notices speeding until something goes wrong. **TruckTrack** solves this.

This repository holds the whole system: the **web app** in `frontend/` (Angular 22, shown in the browser as *Roadsight*) and the **API** in `backend/` (ASP.NET Core, .NET 10) with PostgreSQL, JWT authentication, SignalR live updates, automatic alerts, a public tracking link for customers, customer e-mails, reports and an audit log.

What the finished system does:

- Dispatchers manage trucks, drivers and delivery zones, and plan trips with **ordered stops**.
- Drivers see their trips and start them. The truck's GPS device (simulated by a console app) sends its location every few seconds.
- Dispatchers watch every moving truck on a **live map** that updates without refreshing.
- The system raises **alerts** automatically: speeding (above 90 km/h) and entering a Restricted zone.
- Each trip has a **public tracking link** that the customer opens without logging in.
- Drivers close each delivery with a **proof of delivery** (photo and receiver name).
- Admins and dispatchers see a **dashboard** (KPIs and charts) and export **trip reports** to Excel or PDF.

---

## ✨ Features

| Area | What is built | Requirement |
| --- | --- | --- |
| Accounts | Admin-created accounts and public user registration with full name, e-mail and password validation | FR-01, Assignment |
| Authentication | Login with e-mail and password, BCrypt password hashing, JWT bearer authentication | FR-02 |
| Password Recovery | Forgot Password and Reset Password using single-use e-mail tokens that expire after 15 minutes | Assignment |
| Profile | Edit own profile, upload a photo, drivers have licence number and expiry | FR-05 |
| User admin | List, search, filter by role, change role, deactivate / activate (deactivated users cannot log in) | FR-06 |
| Trucks | CRUD with plate (unique), model, capacity, status, photo | FR-07 |
| Zones | CRUD for Warehouse, Delivery and Restricted zones with centre point and radius | FR-08 |
| Lists | Server-side pagination, search, filters and sorting on trucks, zones, customers, users, trips | FR-09, FR-13 |
| Trips | Create with ordered stops, assign truck and driver (`409` on double booking), dispatch, close, cancel | FR-10 – FR-12 |
| Trip page | Details, stops with arrival times, alerts and the travelled route | FR-14 |
| Driver app API | My trips, start a trip (`Dispatched` → `InTransit`) | FR-15 |
| Live tracking | Pings saved and pushed to dispatchers with SignalR; live map endpoint | FR-16 – FR-18 |
| Stop arrival | A ping inside a stop's radius marks it arrived (Haversine formula) | FR-19 |
| Proof of delivery | Receiver name and photo per Customer stop; trip becomes `Delivered` when all are done | FR-20 |
| Alerts | Automatic Speeding and Restricted-zone alerts; acknowledge and resolve with a note | FR-21, FR-22 |
| Public tracking | Random-token link, shows only status, stops, last position, ETA; expires 24 h after completion | FR-23 |
| Notifications | In-app notifications with unread counter, and e-mail to the customer at trip start and delivery | FR-24 |
| Dashboard | 4 KPI cards, two charts, driver dashboard | FR-25 – FR-27 |
| Reports | Export trips of a date range to Excel or PDF | FR-28 |
| Extras | Audit log (admins), trip replay endpoint, rate limiting | Brief §10 |

---

## 🖥️ Web app screens

| Screen | Route | Who |
| --- | --- | --- |
| Home and sign in; forced password change on first login | `/` · `/login` · `/change-password` | everyone |
| Dashboard: KPI cards and charts | `/dashboard` | Dispatcher, Admin |
| Live map with moving trucks and alerts | `/live-map` | Dispatcher, Admin |
| Trips: list, plan a trip, details with route replay | `/trips` · `/trips/new` · `/trips/{id}` | Dispatcher, Admin |
| Alerts: acknowledge and resolve | `/alerts` | Dispatcher, Admin |
| Trucks, zones and customers | `/trucks` · `/zones` · `/customers` | Dispatcher, Admin |
| Trip report with Excel and PDF export | `/reports` | Dispatcher, Admin |
| User management and audit log | `/users` · `/audit-log` | Admin |
| Driver app (phone layout): dashboard, my trips, location sharing, proof of delivery | `/driver/…` | Driver |
| Public tracking page | `/track/{token}` | anyone with the link |
| My profile | `/profile` · `/driver/profile` | signed-in users |

The app has a notification bell with live updates, a light and a dark theme, and works on phone screens.

---

## 🧰 Tech stack

| Layer | Technology |
| --- | --- |
| Web app | **Angular 22** (standalone components, signals), TypeScript |
| UI libraries | Bootstrap 5, Leaflet (maps), Chart.js, Lucide icons, `@microsoft/signalr` |
| Runtime | .NET 10, C# |
| Web framework | ASP.NET Core Web API (controllers, attribute routing) |
| Database | PostgreSQL with **EF Core 10 Code First** and migrations (`Npgsql.EntityFrameworkCore.PostgreSQL` 10.0) |
| Authentication | JWT bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`), passwords hashed with **BCrypt** |
| Validation | **FluentValidation** 12.2 |
| Real time | **SignalR** (`/hubs/tracking`) |
| E-mail | **MailKit** 5.1 (SMTP, works with Mailtrap or smtp4dev) |
| Reports | **ClosedXML** (Excel) and **QuestPDF** (PDF) |
| API docs | **Swashbuckle** (Swagger UI with the JWT *Authorize* button) |
| Rate limiting | ASP.NET Core built-in rate limiter (fixed window) |
| Images | Local file storage under `wwwroot/images` |
| Simulator | .NET console app using `HttpClient` |

```mermaid
flowchart LR
    subgraph Client["Clients"]
        A[Angular web app]
        S[GPS simulator]
        C[Customer browser]
    end
    subgraph API["TruckTracker.API"]
        direction TB
        MW[Exception handler · CORS · JWT · Rate limiter]
        CT[Controllers]
        HUB[SignalR hub]
    end
    subgraph INF["TruckTracker.Infrastructure"]
        SV[Services]
        RP[Repositories]
        INT[Audit interceptor]
    end
    DB[(PostgreSQL)]
    SMTP[(SMTP server)]
    FS[(wwwroot images)]

    A -->|REST + JWT| MW
    S -->|login + pings| MW
    C -->|public link| MW
    MW --> CT --> SV --> RP --> DB
    SV --> SMTP
    SV --> FS
    SV --> HUB
    HUB -. live pings and alerts .-> A
    INT -. writes AuditLogs .-> DB
```

---

## 🧱 Architecture

The solution follows the **Onion architecture**. Dependencies point inwards: the Core project knows nothing about the database, the web or any framework.

```mermaid
flowchart TB
    subgraph Onion["Onion architecture"]
        direction TB
        API["<b>TruckTracker.API</b><br/>Controllers · Program.cs · Hubs · Middleware · Filters · RateLimiting"]
        INF["<b>TruckTracker.Infrastructure</b><br/>AppDbContext · Configurations · Repositories · Services · Security · Storage · Seeder"]
        CORE["<b>TruckTracker.Core</b><br/>Entities · Enums · DTOs · Service and repository interfaces · Validators · Exceptions · Settings"]
    end
    API --> INF
    API --> CORE
    INF --> CORE
```

| Project | Contains | References |
| --- | --- | --- |
| `TruckTracker.Core` | Entities, enums, DTO records, interfaces (`IXRepository`, `IXService`), FluentValidation validators, custom exceptions, settings classes, mapping extensions | nothing (only FluentValidation) |
| `TruckTracker.Infrastructure` | `AppDbContext`, `IEntityTypeConfiguration<T>` classes, repositories, services with the business rules, BCrypt and JWT services, MailKit sender, image storage, seeder, audit interceptor | Core |
| `TruckTracker.API` | Thin controllers, `Program.cs`, `TrackingHub`, global exception handler, validation filter, rate limit policies | Core, Infrastructure |
| `TruckTracker.Simulator` | GPS simulator console app | none (talks to the API over HTTP) |

Design rules used everywhere:

- **Controllers are thin**: they translate HTTP to a service call, with no business logic and no `try/catch`.
- **Business rules live in services** (status transitions, conflicts, alert rules). The client can never set a status directly.
- **Async all the way**: repository → service → controller, with `async/await` and no `.Result` or `.Wait()`.
- **DTOs only** cross the API boundary (`Create…Dto`, `Update…Dto`, `…ResponseDto`); mapping is done with extension methods.
- **Read-only queries** use `AsNoTracking` and project into DTOs; counts and filters run in the database (no N+1).
- **All dates are stored in UTC.**

### Request pipeline

```mermaid
sequenceDiagram
    autonumber
    participant C as Client
    participant P as Pipeline
    participant K as Controller
    participant S as Service
    participant R as Repository
    participant D as PostgreSQL

    C->>P: HTTP request (+ Bearer token)
    P->>P: Exception handler → HTTPS → static files → CORS
    P->>P: Authentication (JWT) → Authorization (roles) → Rate limiter
    P->>K: Route to action
    K->>S: Call service with DTO
    S->>S: Validate (FluentValidation) and apply business rules
    S->>R: Repository call
    R->>D: SQL through EF Core
    D-->>R: Rows
    R-->>S: Entity or DTO
    S-->>K: Result DTO
    K-->>C: 200 / 201 / 204 or ProblemDetails
```

---

## 🗄️ Data model

The database has **11 tables**: the 8 entities of the brief plus `Customer`, `TripStop` (the many-to-many link between trips and zones) and `AuditLog`.

![ERD](Docs/erd.png)

```mermaid
erDiagram
    Role ||--o{ User : "has"
    User ||--o{ Trip : "drives"
    User ||--o{ Notification : "receives"
    User ||--o{ AuditLog : "performs"
    User ||--o{ Alert : "handles"
    Truck ||--o{ Trip : "carries"
    Customer ||--o{ Trip : "orders"
    Customer ||--o{ Zone : "owns delivery zones"
    Trip ||--o{ TripStop : "has"
    Zone ||--o{ TripStop : "is visited in"
    Trip ||--o{ LocationPing : "records"
    Trip ||--o{ Alert : "raises"

    User {
        int Id PK
        int RoleId FK
        string FullName
        string Email UK
        string PhoneNumber
        string PasswordHash
        string PhotoUrl
        string LicenceNumber
        date LicenceExpiry
        bool IsActive
        bool MustChangePassword
        datetime CreatedAt
    }
    Role {
        int Id PK
        string Name UK
    }
    Truck {
        int Id PK
        string PlateNumber UK
        string Model
        decimal CapacityTons
        string Status
        string PhotoUrl
    }
    Customer {
        int Id PK
        string Name
        string Phone
        string Email
        bool IsActive
    }
    Zone {
        int Id PK
        int CustomerId FK
        string Name
        string Type
        double Latitude
        double Longitude
        double RadiusMeters
    }
    Trip {
        int Id PK
        string Reference UK
        int CustomerId FK
        int TruckId FK
        int DriverId FK
        string CustomerName
        string CustomerPhone
        string CustomerEmail
        datetime PlannedStart
        datetime ExpectedArrival
        datetime StartedAt
        datetime DeliveredAt
        datetime CompletedAt
        string Status
        string TrackingToken UK
        string CancelReason
        datetime CreatedAt
    }
    TripStop {
        int Id PK
        int TripId FK
        int ZoneId FK
        int Sequence
        datetime ArrivedAt
        string ReceiverName
        string PodPhotoUrl
    }
    LocationPing {
        int Id PK
        int TripId FK
        double Latitude
        double Longitude
        double SpeedKmh
        datetime RecordedAt
    }
    Alert {
        int Id PK
        int TripId FK
        string Type
        string Message
        double Latitude
        double Longitude
        string Status
        datetime CreatedAt
        int HandledById FK
        datetime HandledAt
        string ResolutionNote
    }
    Notification {
        int Id PK
        int UserId FK
        string Title
        string Message
        string Link
        bool IsRead
        datetime CreatedAt
    }
    AuditLog {
        int Id PK
        int UserId FK
        string Action
        string EntityName
        string EntityId
        string Details
        datetime Timestamp
    }
```

Rules the database protects:

| Rule | How |
| --- | --- |
| `TrackingToken` is unique and random (43 URL-safe characters, never the trip Id) | unique index + `TrackingTokens.New()` |
| `User.Email`, `Truck.PlateNumber`, `Trip.Reference`, `Role.Name` are unique | unique indexes |
| A trip cannot visit the same sequence number twice | unique index on `(TripId, Sequence)` |
| Fast route and replay queries | index on `LocationPing (TripId, RecordedAt)` |
| No second *Open* alert of the same type for the same trip within 5 minutes | rule in `AlertService` + index on `Alert (TripId, Type, Status)` |
| Dates are stored in UTC | `DateTime.UtcNow`, all inputs converted with `ToUniversalTime()` |

---

## 🔄 Workflows

The service layer owns the transition rules. Any request that is not in these tables is refused with **400 Bad Request** and a clear message.

### Trip lifecycle

```mermaid
stateDiagram-v2
    [*] --> Planned: Dispatcher creates (at least one stop)
    Planned --> Dispatched: Dispatch (truck + driver required, driver notified)
    Dispatched --> InTransit: Driver starts (truck OnTrip, customer e-mailed the tracking link)
    InTransit --> Delivered: Proof of delivery at every Customer stop (dispatcher notified, customer e-mailed)
    Delivered --> Completed: Dispatcher closes (truck Available, link expires after 24 h)
    Planned --> Cancelled: Cancel with a reason
    Dispatched --> Cancelled: Cancel with a reason (driver notified)
    Completed --> [*]
    Cancelled --> [*]
```

Pings are accepted **only** while a trip is `InTransit`. A truck or a driver cannot be on two trips that are `Dispatched` or `InTransit` at the same time (**409 Conflict**).

### Alert lifecycle

```mermaid
stateDiagram-v2
    [*] --> Open: Rule broken (speed above 90 km/h, or ping inside a Restricted zone)
    Open --> Acknowledged: Dispatcher acknowledges (who handled it is saved)
    Acknowledged --> Resolved: Dispatcher resolves (note is required)
    Resolved --> [*]
```

### The delivery journey

```mermaid
sequenceDiagram
    autonumber
    actor Disp as Dispatcher
    actor Drv as Driver
    participant API as TruckTrack API
    participant GPS as GPS simulator
    actor Cust as Customer

    Disp->>API: Create trip with 2 stops, assign truck and driver
    Disp->>API: Dispatch
    API-->>Drv: Notification "Trip assigned"
    Drv->>API: Start trip
    API-->>Cust: E-mail with the tracking link
    API-->>Disp: Notification "Trip started"
    loop every 2 seconds
        GPS->>API: POST ping (lat, lon, speed)
        API-->>Disp: SignalR "ping" (live map moves)
    end
    GPS->>API: Ping at 105 km/h
    API-->>Disp: SignalR "alert" + notification "New alert"
    Disp->>API: Acknowledge, then resolve with a note
    Cust->>API: Open /api/track/{token}
    API-->>Cust: Status, stops, last position, ETA
    Drv->>API: Proof of delivery (photo + receiver name)
    API-->>Disp: Notification "Trip delivered"
    API-->>Cust: E-mail "delivered"
    Disp->>API: Close trip (Completed)
```

---

## ⚡ Real-time updates (SignalR)

Hub URL: `/hubs/tracking` (JWT required; browsers send the token as `?access_token=` because WebSockets cannot set headers).

| Event | Sent to | Payload | Raised when |
| --- | --- | --- | --- |
| `ping` | group `dispatchers` (Dispatcher and Admin connections) | truck, driver, position, speed, time | a ping is saved |
| `alert` | group `dispatchers` | alert id, trip, type, message, position, time | an alert is created |
| `notification` | the single user | title, message, link | any in-app notification is created |

---

## 🔐 Roles and permissions

There are three roles: Admin, Dispatcher and Driver. Admins can create accounts for staff and drivers, while new users can also register through the public registration page. Every permission is enforced on the API, not only in the UI.

| Action | Customer (link) | Driver | Dispatcher | Admin |
| --- | :---: | :---: | :---: | :---: |
| View one trip by its tracking link | ✅ | ✅ | ✅ | ✅ |
| Log in, edit own profile | ❌ | ✅ | ✅ | ✅ |
| Manage users and roles | ❌ | ❌ | ❌ | ✅ |
| Manage trucks, zones and customers | ❌ | ❌ | ✅ | ✅ |
| Create, edit, assign, dispatch, close and cancel trips | ❌ | ❌ | ✅ | ✅ |
| See own trips, start a trip, send location | ❌ | own only | ❌ | ❌ |
| Record proof of delivery | ❌ | own trips | ❌ | ❌ |
| Live map of all trucks | ❌ | ❌ | ✅ | ✅ |
| Acknowledge and resolve alerts | ❌ | ❌ | ✅ | ✅ |
| Dashboard | ❌ | own trips | full | full |
| Export reports | ❌ | ❌ | ✅ | ✅ |
| Audit log | ❌ | ❌ | ❌ | ✅ |

`401 Unauthorized` means no or an invalid token. `403 Forbidden` means a valid token with the wrong role.

---

## 📡 API reference

Swagger UI is at `https://localhost:7074/swagger` (Development). All list endpoints return the same paged shape:

```json
{ "items": [], "page": 1, "pageSize": 10, "totalCount": 0, "totalPages": 0 }
```

### Authentication and profile

| Method | Route | Roles | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | anonymous · **5/min per IP** | Returns `token`, `expiresAt`, `userId`, `fullName`, `role`, `mustChangePassword` |
| POST | `/api/auth/register` | anonymous | Registers a new user with full name, e-mail and password |
| POST | `/api/auth/forgot-password` | anonymous | Requests a password reset e-mail; returns a generic response |
| POST | `/api/auth/reset-password` | anonymous | Resets the password using a valid, one-use token that expires after 15 minutes |
| GET | `/api/auth/me` | any signed-in user | Current user from the token |
| POST | `/api/auth/change-password` | any signed-in user | Needs the current password; new password at least 8 characters. Clears `mustChangePassword` |
| GET · PUT | `/api/profile` | any signed-in user | Read and edit own profile (licence fields for drivers) |
| POST | `/api/profile/photo` | any signed-in user | Upload a profile photo (`multipart/form-data`, field `photo`) |

### Users (Admin)

| Method | Route | Description |
| --- | --- | --- |
| POST | `/api/users` | Create an account with a temporary password (`201`, e-mail must be unique) |
| GET | `/api/users?page&pageSize&search&role` | Paged list with search and role filter |
| GET | `/api/users/{id}` | One user |
| PUT | `/api/users/{id}/role` | Change role |
| POST | `/api/users/{id}/deactivate` · `/activate` | Deactivated users cannot log in |

### Trucks, customers and zones (Dispatcher, Admin)

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/trucks?page&pageSize&search&status&sortBy&desc` | Paged list; `sortBy` plate / model / capacity |
| GET · POST | `/api/trucks` · `/api/trucks/{id}` | Read, create (`409` on duplicate plate) |
| PUT · DELETE | `/api/trucks/{id}` | Update, delete (`409` if the truck has trips) |
| POST | `/api/trucks/{id}/photo` | Truck photo |
| GET · POST · PUT · DELETE | `/api/customers[/{id}]` | Customers (`?search&isActive`); delete is blocked while trips exist |
| GET · POST · PUT · DELETE | `/api/zones[/{id}]` | Zones (`?search&type&customerId`) |
| GET · POST | `/api/customers/{customerId}/zones` | Delivery zones of one customer |

### Trips (Dispatcher, Admin)

| Method | Route | Description |
| --- | --- | --- |
| POST | `/api/trips` | Create with ordered stops. Status starts as `Planned` |
| GET | `/api/trips?page&pageSize&search&status&customerId&driverId&truckId&from&to&sortBy&desc` | Paged list; `sortBy` plannedStart (default) / reference / customer |
| GET | `/api/trips/{id}` · `/api/trips/{id}/details` | Trip, or trip with truck, driver, alerts and route |
| PUT | `/api/trips/{id}/assign` | Body `{truckId, driverId}`; truck must be Available, driver active |
| POST | `/api/trips/{id}/dispatch` | `Planned` → `Dispatched`, notifies the driver |
| POST | `/api/trips/{id}/close` | `Delivered` → `Completed`, truck becomes Available |
| POST | `/api/trips/{id}/cancel` | Body `{reason}`; only `Planned` or `Dispatched` |
| GET | `/api/trips/{id}/pings` | Saved pings of a trip |
| GET | `/api/trips/{id}/replay` | Pings in time order, thinned to one every 10 s, plus the alerts (only for `Delivered` / `Completed` trips) |

### Driver

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/driver/trips` | My trips |
| POST | `/api/driver/trips/{tripId}/start` | `Dispatched` → `InTransit` |
| POST | `/api/driver/trips/{tripId}/pings` | `{latitude, longitude, speedKmh, recordedAt?}` · **60/min per driver** · only while `InTransit` |
| POST | `/api/driver/trips/{tripId}/stops/{stopId}/proof` | `multipart/form-data`: `receiverName`, `photo` (jpg, jpeg, png, webp, max 2 MB) |
| GET | `/api/dashboard/driver` | My trips this month, on-time rate, my alerts |

### Alerts, live map and notifications

| Method | Route | Roles | Description |
| --- | --- | --- | --- |
| GET | `/api/alerts?page&pageSize&status&type&tripId` | Dispatcher, Admin | Paged alerts |
| POST | `/api/alerts/{id}/acknowledge` | Dispatcher, Admin | `Open` → `Acknowledged` |
| POST | `/api/alerts/{id}/resolve` | Dispatcher, Admin | Body `{note}` (required) → `Resolved` |
| GET | `/api/live-map` | Dispatcher, Admin | Trucks that are In Transit with the last position |
| GET | `/api/notifications?page&pageSize` | any signed-in user | My notifications (page size capped at 50) |
| GET | `/api/notifications/unread-count` | any signed-in user | Number for the navbar badge |
| POST | `/api/notifications/{id}/read` · `/read-all` | any signed-in user | Mark read |

### Dashboard, reports and audit

| Method | Route | Roles | Description |
| --- | --- | --- | --- |
| GET | `/api/dashboard/kpis` | Dispatcher, Admin | `trucksOnTheRoad`, `tripsToday`, `onTimeRatePercent` (last 30 days), `openAlerts` |
| GET | `/api/dashboard/trips-completed` | Dispatcher, Admin | Trips per day, last 14 days (line chart) |
| GET | `/api/dashboard/alerts-by-type` | Dispatcher, Admin | Alerts by type, last 30 days (bar chart) |
| GET | `/api/reports/trips?from&to&format=excel\|pdf` | Dispatcher, Admin | Trip report file. `from` and `to` are required (max 366 days) |
| GET | `/api/audit-logs?page&pageSize&userId&action&from&to` | Admin | Who did what and when (page size capped at 50) |

### Public tracking (no login)

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/track/{token}` | Status, stops, last position and expected arrival, **nothing else**. **30/min per IP**. `404` for an unknown or expired token |

---

## 🛡️ Cross-cutting concerns

### Errors

Every error uses one **ProblemDetails** shape (`status`, `title`, `detail`, `traceId`, and `errors` for validation). The global exception handler maps exceptions to status codes and never leaks a stack trace.

| Exception | Status |
| --- | --- |
| `ValidationException` (FluentValidation) | 400 with `errors` grouped by property |
| `BadRequestException`, `InvalidFileException` | 400 |
| `UnauthorizedException` | 401 |
| `ForbiddenException` | 403 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| anything else | 500 `An unexpected error occurred` |

### Rate limiting

Fixed-window limiter, `429 Too Many Requests` with a `Retry-After` header and a small JSON body.

| Policy | Endpoint | Limit | Partition |
| --- | --- | --- | --- |
| `login` | `POST /api/auth/login` | 5 per minute | IP address |
| `public-tracking` | `GET /api/track/{token}` | 30 per minute | IP address |
| `pings` | `POST /api/driver/trips/{id}/pings` | 60 per minute | driver (from the token) |

The GPS simulator sends 30 pings per minute and is never limited.

### Notifications

| Event | Who is notified |
| --- | --- |
| Trip dispatched | the driver ("Trip assigned") |
| Trip cancelled | the driver |
| Trip started | all active dispatchers |
| Stop arrived | all active dispatchers |
| Trip delivered | all active dispatchers (and the customer by e-mail) |
| New alert | all active dispatchers (and pushed live to the map) |

Customer e-mails (MailKit): *trip started* (with the public tracking link) and *trip delivered*. A failed e-mail is logged and never fails the trip. With no SMTP host configured, e-mails are skipped.

### Audit log

A `SaveChanges` interceptor records who did what and when: `TripCreated`, `TripAssigned`, `TripCancelled`, `AlertResolved`, `RoleChanged`, `UserDeactivated`, `ZoneAdded`, `ZoneModified`, `ZoneDeleted`.

### Validation and security

- FluentValidation rules on every input DTO (lengths, e-mail, phone `7–20` digits, coordinates in range, radius greater than 0, passwords of at least 8 characters, reason and note required).
- Passwords are hashed with BCrypt; login errors never say whether the e-mail or the password was wrong.
- JWT is validated for issuer, audience, signature and lifetime (no clock skew). The signing key is **never committed**; the API refuses to start without `Jwt:Key`.
- Uploads accept `.jpg`, `.jpeg`, `.png`, `.webp` up to 2 MB. The file **content** must match its extension (JPEG, PNG or WebP signature), so a renamed HTML or executable file is refused with `400`. Files are saved under a random GUID file name and never use the client's file name.
- A user who still has a temporary password cannot use the API until it is changed (see Notes).
- Public tracking uses a 43-character random token, so a customer cannot guess another customer's link.

---

## 🚀 Getting started

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download), [Node.js](https://nodejs.org) (22.22.3+, 24.15+ or 26) and PostgreSQL running locally. (Optional: [Mailtrap](https://mailtrap.io) or [smtp4dev](https://github.com/rnwood/smtp4dev) to see the customer e-mails.)

### API

1. **Clone** the repository and open a terminal in `backend/TruckTracker.API`.

2. **Connection string** (stored in user secrets, never committed):

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=TruckTrackerDB;Username=postgres;Password=YOUR_PASSWORD"
   ```

3. **JWT key** (any long random text, at least 32 characters):

   ```powershell
   dotnet user-secrets set "Jwt:Key" "YOUR_LONG_RANDOM_KEY_AT_LEAST_32_CHARACTERS"
   ```

4. **Optional SMTP settings** for the customer e-mails (skip them and e-mails are simply not sent):

   ```powershell
   dotnet user-secrets set "Smtp:Host" "sandbox.smtp.mailtrap.io"
   dotnet user-secrets set "Smtp:Username" "YOUR_SMTP_USERNAME"
   dotnet user-secrets set "Smtp:Password" "YOUR_SMTP_PASSWORD"
   ```

5. **Create the database.** This creates every table and loads the roles, the admin and the demo data (the seeder runs once, on an empty database):

   ```powershell
   dotnet ef database update --project ../TruckTracker.Infrastructure --startup-project .
   ```

   In Visual Studio you can run `Update-Database` in the Package Manager Console instead (default project `TruckTracker.Infrastructure`, startup project `TruckTracker.API`).

6. **Run the API** with HTTPS, which the web app expects at `https://localhost:7074` (trust the development certificate once):

   ```powershell
   dotnet dev-certs https --trust
   ```

   ```powershell
   dotnet run --launch-profile https
   ```

7. **Open Swagger** at <https://localhost:7074/swagger>, log in with `POST /api/auth/login`, click **Authorize** and paste the token.

### Web app

With the API running, open a second terminal in the repository root:

```powershell
cd frontend
```

```powershell
npm install
```

```powershell
npm start
```

Then open <http://localhost:4200> and sign in with one of the [demo logins](#-demo-data-and-logins). The API address is set in `frontend/src/environments/`. `npm run build` makes a production build.

---

## ⚙️ Configuration

`TruckTracker.API/appsettings.Example.json` lists every setting the project needs. Secrets stay in user secrets or environment variables.

| Setting | Meaning | Where |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string | user secrets |
| `Jwt:Key` | Signing key, at least 32 characters | user secrets |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` | Token settings (default `TruckTrack`, `TruckTrack`, `60`) | `appsettings.json` |
| `Smtp:Host`, `Port`, `Username`, `Password`, `FromEmail`, `FromName`, `UseStartTls` | Customer e-mails | user secrets |
| `Frontend:BaseUrl` | Base of the public tracking link in e-mails | `appsettings.json` |
| `Cors:Origins` | Allowed browser origins (default `http://localhost:4200`) | `appsettings.json` |

Environment variables work too, for example `Jwt__Key` and `ConnectionStrings__DefaultConnection`.

---

## 🌱 Demo data and logins

The seeder runs when the database is created (step 5 above) and loads: **1 Admin, 2 Dispatchers, 6 Drivers, 6 trucks, 4 customers, 10 zones (2 Restricted) and 52 trips** over the last 30 days in every status, with pings and alerts, so the dashboard charts show real numbers.

| Role | E-mail | Password |
| --- | --- | --- |
| Admin | `admin@trucktrack.local` | `Admin@123` |
| Dispatcher | `sara.dispatcher@trucktrack.local`, `omar.dispatcher@trucktrack.local` | `Demo@123` |
| Driver | `ahmad.driver@trucktrack.local`, `yazan.driver@trucktrack.local`, `khaled.driver@trucktrack.local`, `mahmoud.driver@trucktrack.local`, `fadi.driver@trucktrack.local`, `rami.driver@trucktrack.local` | `Demo@123` |

> These are demo accounts for local development only.

---

## 🛰️ GPS simulator

`TruckTracker.Simulator` plays the truck's GPS tracker: it logs in as a driver, starts the trip and sends a ping every 2 seconds along a prepared route.

| Route | What happens |
| --- | --- |
| `short` | Main Warehouse → Al-Noor Sweifieh at normal speed |
| `speeding` | Same way, one part at 105 km/h → one **Speeding** alert |
| `restricted` | Through the Military Area → one **Restricted zone** alert |

```powershell
cd backend/TruckTracker.Simulator
dotnet run -- --Simulator:TripId 39 --Simulator:DriverEmail mahmoud.driver@trucktrack.local --Simulator:Route speeding
```

The trip must be **Dispatched** and assigned to `Simulator:DriverEmail`. In a freshly seeded database trip `39` is Dispatched to Mahmoud. See [`Docs/simulator.md`](Docs/simulator.md) for the details.

---

## 🧪 Try the full journey

In the web app, with the API and `npm start` running:

1. Sign in as a **dispatcher**, plan a trip with a Warehouse stop and a Delivery stop, assign an available truck and a free driver, and dispatch it.
2. Sign in as that **driver** in another browser and start the trip, or let the **simulator** do it.
3. As the dispatcher, watch the truck move on the **Live map** and the **speeding alert** appear.
4. Acknowledge the alert, then resolve it with a note.
5. On the trip page, open the **public tracking link** as the customer.
6. As the driver, record the **proof of delivery** at each Delivery stop. The trip becomes `Delivered`.
7. As the dispatcher, **close** the trip, play the **route replay** and export the **trip report**.

---

## 📂 Project structure

```text
trucktracker-02
├── Docs/                          erd.png, simulator.md, setup guide
├── README.md
├── frontend/
│   ├── public/                    images and other static files
│   └── src/
│       ├── app/
│       │   ├── Core/              services, guards, interceptors, map helpers
│       │   ├── Models/            DTO interfaces that match the API
│       │   ├── Pages/             one folder per screen
│       │   └── Shared/            layouts, reusable components, pipes
│       ├── environments/          API address
│       └── styles/                Roadsight design styles
└── backend/
    ├── TruckTracker.slnx
    ├── TruckTracker.Core/
    │   ├── Constants/             Roles
    │   ├── DTOs/                  request and response records per feature
    │   ├── Entities/ · Enums/
    │   ├── Exceptions/            NotFound, BadRequest, Conflict, Forbidden, Unauthorized, InvalidFile
    │   ├── Repositories/          repository interfaces
    │   ├── Mappings/              entity ↔ DTO extension methods
    │   ├── Services/              service interfaces
    │   ├── Settings/              Jwt, Smtp, Frontend
    │   └── Validators/            FluentValidation validators
    ├── TruckTracker.Infrastructure/
    │   ├── Data/                  AppDbContext, Configurations, Interceptors, DbSeeder
    │   ├── Migrations/            EF Core migrations
    │   ├── Repositories/          EF Core queries
    │   ├── Security/              BCrypt hasher, JWT token service
    │   ├── Services/              business rules, e-mail, reports, geo, notifications
    │   └── Storage/               local image storage
    ├── TruckTracker.API/
    │   ├── Controllers/           16 thin controllers
    │   ├── Hubs/                  TrackingHub, SignalR sender
    │   ├── Middleware/            GlobalExceptionHandler
    │   ├── Filters/               FluentValidationFilter
    │   ├── RateLimiting/          RateLimits policies
    │   └── Program.cs
    └── TruckTracker.Simulator/    GPS simulator console app
```

---

## 🤝 Team workflow

- **Every task is an issue** whose title starts with the requirement ID (for example *FR-17 Send a location ping*).
- **Every issue gets its own branch** from the latest `main` (`feature/17-location-ping`, `fix/52-eta-timezone`).
- **Small, clear commits** with the issue number: `feat: add location ping endpoint (#17)`, `fix: reject pings for trips that are not In Transit (#17)`.
- **Pull requests** say `Closes #17`, and **another member reviews and approves** before merging. Nobody pushes directly to `main`.
- Secrets are never committed; generated files (`bin/`, `obj/`) are ignored.

---

## 👥 Contributors

| Member | API (backend) | Web app (frontend) |
| --- | --- | --- |
| **Lina** — Team leader · [@Lena-2003-Kh](https://github.com/Lena-2003-Kh) | Solution setup and Onion architecture, error handling and Swagger, **trips** (create, list, details, assign, dispatch, close, cancel), **SignalR hub** and live push of pings and alerts, **live map**, in-app **notifications**, **rate limiting**, alert notifications, final backend review, pull request reviews | Angular setup, layouts and shared code, **trips** (list, create, details) |
| **Shahed Alkaraki** · [@shahedkaraki](https://github.com/shahedkaraki) | **Trucks**, **customers** and **zones** CRUD with pagination, search, filters and sorting, truck photo upload, **dashboard** (KPIs, charts, driver dashboard), **GPS simulator** and its routes, **audit log** (entity, interceptor, migration, admin endpoint with filters) | **dashboard**, **trucks**, **customers**, **zones**, driver dashboard |
| **Aya** · [@ayakaraf28](https://github.com/ayakaraf28) | **Driver trips** (my trips, start trip), **location pings** (entity, migration, saving, In Transit rule), **stop arrival** with the Haversine distance, **proof of delivery**, **trip replay**, driver notifications | **driver trips** and trip page with location sharing and proof of delivery, **route replay** |
| **Rooa Abu Arqoup** · [@RoaaAbuArqoup](https://github.com/RoaaAbuArqoup) | **Alerts** (entity, automatic Speeding and Restricted-zone alerts, 5-minute duplicate rule, acknowledge and resolve), **Haversine geo service**, **public tracking link**, **reports** (Excel and PDF export), **seed data**, rate-limit and alert-notification track, **ERD image** | **alerts**, **live map**, **public tracking page**, **trip report** |
| **Hourieh Jebawi** · [@Hourieh2001](https://github.com/Hourieh2001)| **Accounts and security**: users, roles and notifications entities, **JWT login** and seeded admin, Swagger JWT support, admin **user management**, change password, **profile and photo upload**, **e-mail service** (MailKit) and the **customer trip e-mails** | sign in and password, **users**, **profile**, **audit log**, **notification bell** |

---

## 📝 Notes

- **Zone types** are `Warehouse`, `Restricted` and `Delivery` (the brief calls the last one `Customer`).
- **Delivery zones belong to a customer.** A trip can only use the Delivery zones of its own customer, never a Restricted zone, and needs at least one Delivery stop. Only Delivery stops need a proof of delivery.
- **First login (FR-01):** an account created by an Admin has `mustChangePassword = true`. The user can log in, but every endpoint except `POST /api/auth/change-password` and `GET /api/auth/me` answers `403` ("You must change your temporary password…") until the password is changed. The login response carries the flag so the client can redirect to the change-password page. The seeded demo users do not have the flag.
- Uploaded images are saved under `TruckTracker.API/wwwroot/images/{profiles,trucks,pod}`; the folder is created on start.
- Dates are stored in UTC. The exported trip report (Excel and PDF) and the customer e-mails show them in **Jordan time**.
- Swagger is enabled in the Development environment.

## 📝 Commit History

The project's development progress and implementation history can be reviewed through the Git commit history.

[View all commits on the main branch](https://github.com/shahedkaraki/trucktracker/commits/main/)