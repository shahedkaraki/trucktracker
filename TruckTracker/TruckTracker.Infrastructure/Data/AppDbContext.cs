using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;
namespace TruckTracker.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Finds every IEntityTypeConfiguration<T> class in this project
            // (Data/Configurations), so teammates never need to edit this method.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            
        }

        // Expose the Trucks entity set for querying and managing truck records.
        public DbSet<Truck> Trucks => Set<Truck>();
    }
}
