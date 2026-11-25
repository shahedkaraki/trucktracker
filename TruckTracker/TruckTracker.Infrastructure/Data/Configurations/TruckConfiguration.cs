using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations
{
    public class TruckConfiguration : IEntityTypeConfiguration<Truck>
    {
        public void Configure(EntityTypeBuilder<Truck> builder) 
        {

            // Configure PlateNumber as required
            // with a maximum length of 20 characters.
            builder.Property(t=>t.PlateNumber).IsRequired().HasMaxLength(20);

            // Enforce a unique index on PlateNumber to prevent duplicate truck registrations.
            builder.HasIndex(t => t.PlateNumber).IsUnique();

            // Configure Model as required with a maximum length of 100 characters.
            builder.Property(t => t.Model).IsRequired().HasMaxLength(100);

            // Configure CapacityTons to support up to 6 digits, including 2 decimal places.
            builder.Property(t => t.CapacityTons).HasPrecision(6,2);

            // Ensure the truck capacity is greater than zero.
            builder.ToTable(t => t.HasCheckConstraint("CK_Trucks_CapacityTons_Positive",
            "\"CapacityTons\" > 0"));

            // Store Status as a string in the database with a maximum length of 20 characters.
            builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

            // Configure PhotoUrl with a maximum length of 300 characters.
            builder.Property(t => t.PhotoUrl).HasMaxLength(300);
        }
    }
}
