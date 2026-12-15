using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TruckTracker.API.Middleware;
using TruckTracker.Core.Storage;
using TruckTracker.Core.Exceptions;
using TruckTracker.Infrastructure.Data;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TruckTracker.Core.Settings;
using TruckTracker.Infrastructure.Security;
using TruckTracker.Infrastructure.Repositories;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;
using TruckTracker.Infrastructure.Storage;
using TruckTracker.API.Filters;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Register services ----------

// Registers API controllers and serializes enum values as strings in JSON.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationFilter>();
})
.AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter()));

// --- Customers (Shahed) ---
// Registers the repository responsible for Customer database operations.
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Registers the service responsible for Customer business logic.
builder.Services.AddScoped<ICustomerService, CustomerService>();

// --- Trucks (Shahed) ---
// Registers the repository responsible for truck database operations.
builder.Services.AddScoped<ITruckRepository, TruckRepository>();

// Registers the service responsible for truck business logic.
builder.Services.AddScoped<ITruckService, TruckService>();

// --- Zones (Shahed) ---
// Registers the repository responsible for Zone database operations.
builder.Services.AddScoped<IZoneRepository, ZoneRepository>();
// Registers the service responsible for Zone business logic.
builder.Services.AddScoped<IZoneService, ZoneService>();

// --- Dashboard (Shahed) ---
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

//Driver and Live tracking (Aya)
builder.Services.AddScoped<IDriverTripRepository, DriverTripRepository>();
builder.Services.AddScoped<IDriverTripService, DriverTripService>();

//--- Pings(Aya)--
builder.Services.AddScoped<IPingRepository, PingRepository>();
builder.Services.AddScoped<IPingService, PingService>();

// --- Trips (Lina) ---
// Dependency Injection (Lecture 3): "when something asks for ITripRepository, give it a TripRepository".
//   ITripRepository -> TripRepository : reads and saves trips (Infrastructure/Repositories)
//   ITripService    -> TripService    : the trip business rules: create, assign, dispatch, close, cancel (Infrastructure/Services)
// Both are Scoped (one instance per HTTP request), matching AppDbContext.
// The trip validators (Core/Validators/TripValidators.cs) need no line here: the
// AddValidatorsFromAssembly call further down registers every validator in Core automatically.
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<ITripService, TripService>();

// --- Reports (Rooa) ---
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
builder.Services.AddScoped<IReportService, ReportService>();

// Swagger UI (Lecture 2). Member 2 adds the JWT "Authorize" button later.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// Database: PostgreSQL via EF Core. Connection string comes from user secrets.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registers every FluentValidation validator in the Core project.
// Any class from Core works as the marker; teammates never need to edit this line.
builder.Services.AddValidatorsFromAssembly(typeof(NotFoundException).Assembly);

// Global error handling (Lecture 6).
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// ---------- Accounts (Hourieh): JWT Authentication ----------

builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true,
            ValidAudience = jwt.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.Key)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IImageService, LocalImageService>();

// --- Alerts (Rooa) ---
builder.Services.AddScoped<IAlertRepository, AlertRepository>();
builder.Services.AddSingleton<IGeoService, GeoService>();
builder.Services.AddScoped<IAlertService, AlertService>();

// Registers public tracking repository and service for anonymous link lookups (FR-23).
builder.Services.AddScoped<ITrackingRepository, TrackingRepository>();
builder.Services.AddScoped<ITrackingService, TrackingService>();

// Trip reports (Roaa)
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<ITripReportService, TripReportService>();

var app = builder.Build();

// ---------- 2. Middleware pipeline (order matters) ----------

// Must be first, so it catches errors from everything after it.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();