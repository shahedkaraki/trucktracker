using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TruckTracker.API.Middleware;
using TruckTracker.Core.Exceptions;
using TruckTracker.Infrastructure.Data;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Repositories;
using TruckTracker.Infrastructure.Services;
using TruckTracker.Core.Validators;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Register services ----------

// Registers API controllers and serializes enum values as strings in JSON.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));


// Registers the repository responsible for truck database operations.
builder.Services.AddScoped<ITruckRepository, TruckRepository>();

// Registers the service responsible for truck business logic.
builder.Services.AddScoped<ITruckService, TruckService>();

// Swagger UI (Lecture 2). Member 2 adds the JWT "Authorize" button later.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database: PostgreSQL via EF Core. Connection string comes from user secrets.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registers every FluentValidation validator in the Core project.
// Any class from Core works as the marker; teammates never need to edit this line.
builder.Services.AddValidatorsFromAssembly(typeof(NotFoundException).Assembly);

// Global error handling (Lecture 6).
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
