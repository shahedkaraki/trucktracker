using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations
{
    public class ZoneConfiguration : IEntityTypeConfiguration<Zone>
    {
        public void Configure(EntityTypeBuilder<Zone> builder)
        {
            builder.Property(z => z.Name).IsRequired().HasMaxLength(100);
            builder.Property(z => z.Type).HasConversion<string>().HasMaxLength(20);
            builder.Property(z => z.Latitude).HasPrecision(10, 7);
            builder.Property(z => z.Longitude).HasPrecision(10, 7);

            // Configure the optional relationship between Zone and Customer.
            builder.HasOne(z => z.Customer)
              .WithMany(c => c.Zones)
              .HasForeignKey(z => z.CustomerId)
              .IsRequired(false)
              .OnDelete(DeleteBehavior.Restrict);

            // Define database-level constraints for zone data integrity.
            builder.ToTable(t =>
            {
                // Ensure that only Delivery zones are associated with a customer.
                t.HasCheckConstraint("CK_Zone_CustomerOnlyForDelivery","""
                    
                    ("Type" = 'Delivery' AND "CustomerId" IS NOT NULL)
                    OR("Type" <> 'Delivery' AND "CustomerId" IS NULL)
                    
                    """);

                // Ensure that the zone radius is greater than zero.
                t.HasCheckConstraint(
                    "CK_Zone_RadiusPositive",
                    "\"RadiusMeters\" > 0");
            });
        }
    }
}
