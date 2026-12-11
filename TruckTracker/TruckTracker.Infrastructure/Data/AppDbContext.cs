
using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
        : DbContext(options)
    {
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Notification> Notifications => Set<Notification>();

        public DbSet<Truck> Trucks => Set<Truck>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Zone> Zones => Set<Zone>();

        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<TripStop> TripStops => Set<TripStop>();
        public DbSet<LocationPing> LocationPings => Set<LocationPing>();

        // --- Alerts ---
        public DbSet<Alert> Alerts => Set<Alert>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all entity configurations from this assembly.
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);
        }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSeeding((context, _) =>
                {
                    DbSeeder.Seed((AppDbContext)context);
                })
                .UseAsyncSeeding(async (context, _, cancellationToken) =>
                {
                    await DbSeeder.SeedAsync((AppDbContext)context);
                });
        }
    }
}
