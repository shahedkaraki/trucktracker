
using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Notification> Notifications => Set<Notification>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Finds every IEntityTypeConfiguration<T> class in this project
            // (Data/Configurations), so teammates never need to edit this method.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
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

        // Expose the Trucks entity set for querying and managing truck records.
        public DbSet<Truck> Trucks => Set<Truck>();

        // Expose the Customers entity set for querying and managing customer records.
        public DbSet<Customer> Customers => Set<Customer>();

        // Expose the Zones entity set for querying and managing geographical zones.
        public DbSet<Zone> Zones => Set<Zone>();
    }
}
